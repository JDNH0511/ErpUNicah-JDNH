using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ComprasController : Controller
{
    private readonly ErpContext _context;

    public ComprasController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var compras = await _context.Compras
            .AsNoTracking()
            .Include(compra => compra.Proveedor)
            .Include(compra => compra.Moneda)
            .Include(compra => compra.MetodoPago)
            .Include(compra => compra.Sucursal)
            .OrderByDescending(compra => compra.Fecha)
            .ToListAsync();

        return View(compras);
    }

    public async Task<IActionResult> Create()
    {
        var model = new CompraCreateViewModel
        {
            Detalles = new List<CompraDetalleInputViewModel> { new() }
        };
        await CargarSelectsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CompraCreateViewModel model)
    {
        var detallesInput = model.Detalles
            .Where(detalle => detalle.ProductoId > 0 && detalle.Cantidad > 0 && detalle.CostoUnitario > 0)
            .ToList();

        if (detallesInput.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Agregue al menos un producto con cantidad y costo validos.");
        }

        if (!ModelState.IsValid)
        {
            await CargarSelectsAsync(model);
            model.Detalles = detallesInput.Count == 0
                ? new List<CompraDetalleInputViewModel> { new() }
                : detallesInput;
            return View(model);
        }

        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(item => item.Id == model.ProveedorId && item.Estado == "Activo");
        if (proveedor == null)
        {
            ModelState.AddModelError(nameof(model.ProveedorId), "Seleccione un proveedor activo.");
        }

        var moneda = await _context.Monedas
            .FirstOrDefaultAsync(item => item.Id == model.MonedaId && item.Activa);
        if (moneda == null)
        {
            ModelState.AddModelError(nameof(model.MonedaId), "Seleccione una moneda activa.");
        }

        var metodoPago = await _context.MetodosPago
            .FirstOrDefaultAsync(item => item.Id == model.MetodoPagoId && item.Activo);
        if (metodoPago == null)
        {
            ModelState.AddModelError(nameof(model.MetodoPagoId), "Seleccione un metodo de pago activo.");
        }

        var sucursal = await _context.Sucursales
            .FirstOrDefaultAsync(item => item.Id == model.SucursalId && item.Activa);
        if (sucursal == null)
        {
            ModelState.AddModelError(nameof(model.SucursalId), "Seleccione una sucursal activa.");
        }

        var idsProductos = detallesInput.Select(detalle => detalle.ProductoId).Distinct().ToList();
        var productos = await _context.Productos
            .Where(producto => idsProductos.Contains(producto.Id))
            .ToDictionaryAsync(producto => producto.Id);

        var idsImpuestos = detallesInput.Select(detalle => detalle.ImpuestoId).Distinct().ToList();
        var impuestos = await _context.Impuestos
            .Where(impuesto => idsImpuestos.Contains(impuesto.Id) && impuesto.Activo)
            .ToDictionaryAsync(impuesto => impuesto.Id);

        for (var index = 0; index < detallesInput.Count; index++)
        {
            var detalle = detallesInput[index];
            if (!productos.TryGetValue(detalle.ProductoId, out var producto))
            {
                ModelState.AddModelError(string.Empty, "Uno de los productos seleccionados no existe.");
            }
            if (!impuestos.ContainsKey(detalle.ImpuestoId))
            {
                ModelState.AddModelError($"Detalles[{index}].ImpuestoId", "Seleccione un impuesto activo.");
            }
        }

        if (!ModelState.IsValid || proveedor == null || moneda == null || metodoPago == null || sucursal == null)
        {
            await CargarSelectsAsync(model);
            model.Detalles = detallesInput;
            return View(model);
        }

        var compra = new Compra
        {
            ProveedorId = proveedor.Id,
            NumeroDocumento = $"TMP-{Guid.NewGuid():N}",
            MonedaId = moneda.Id,
            TasaCambio = moneda.TasaCambioHnl,
            MetodoPagoId = metodoPago.Id,
            SucursalId = sucursal.Id,
            Fecha = model.Fecha,
            Estado = "Pendiente",
            Observaciones = model.Observaciones?.Trim()
        };

        foreach (var detalleInput in detallesInput)
        {
            var producto = productos[detalleInput.ProductoId];
            var impuestoConfigurado = impuestos[detalleInput.ImpuestoId];
            var subtotal = decimal.Round(detalleInput.CostoUnitario * detalleInput.Cantidad, 2);
            var tasaImpuesto = impuestoConfigurado.Tasa;
            var impuesto = decimal.Round(subtotal * tasaImpuesto / 100m, 2);

            compra.Detalles.Add(new CompraDetalle
            {
                ProductoId = producto.Id,
                Cantidad = detalleInput.Cantidad,
                CostoUnitario = detalleInput.CostoUnitario,
                NombreImpuesto = impuestoConfigurado.Nombre,
                TasaImpuesto = tasaImpuesto,
                Subtotal = subtotal,
                Impuesto = impuesto,
                Total = subtotal + impuesto
            });

            compra.Subtotal += subtotal;
            compra.Impuestos += impuesto;
        }

        compra.Total = compra.Subtotal + compra.Impuestos;
        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.Compras.Add(compra);
        await _context.SaveChangesAsync();
        compra.NumeroDocumento = compra.NumeroCompra;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Mensaje"] = $"Compra {compra.NumeroCompra} guardada como pendiente. Recibala para actualizar inventario.";
        return RedirectToAction(nameof(Details), new { id = compra.Id });
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var compra = await _context.Compras
            .AsNoTracking()
            .Include(item => item.Proveedor)
            .Include(item => item.Moneda)
            .Include(item => item.MetodoPago)
            .Include(item => item.Sucursal)
            .Include(item => item.Detalles)
            .ThenInclude(detalle => detalle.Producto)
            .FirstOrDefaultAsync(item => item.Id == id);

        return compra == null ? NotFound() : View(compra);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Recibir(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var compra = await _context.Compras
            .Include(item => item.Detalles)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (compra == null)
        {
            return NotFound();
        }

        if (compra.Estado != "Pendiente")
        {
            TempData["Error"] = "Solo se pueden recibir compras pendientes.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var idsProductos = compra.Detalles.Select(detalle => detalle.ProductoId).Distinct().ToList();
        var inventarios = await _context.InventariosPorSucursal
            .Where(inventario => inventario.SucursalId == compra.SucursalId && idsProductos.Contains(inventario.ProductoId))
            .ToDictionaryAsync(inventario => inventario.ProductoId);

        foreach (var detalle in compra.Detalles)
        {
            if (!inventarios.TryGetValue(detalle.ProductoId, out var inventario))
            {
                inventario = new InventarioSucursal
                {
                    ProductoId = detalle.ProductoId,
                    SucursalId = compra.SucursalId
                };
                _context.InventariosPorSucursal.Add(inventario);
                inventarios.Add(detalle.ProductoId, inventario);
            }

            inventario.Existencia = checked(inventario.Existencia + detalle.Cantidad);
        }

        compra.Estado = "Recibida";
        compra.FechaRecepcion = DateTime.Now;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Mensaje"] = "Compra recibida; las existencias fueron actualizadas.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        var compra = await _context.Compras.FindAsync(id);
        if (compra == null)
        {
            return NotFound();
        }

        if (compra.Estado != "Pendiente")
        {
            TempData["Error"] = "Solo se pueden cancelar compras pendientes.";
            return RedirectToAction(nameof(Details), new { id });
        }

        compra.Estado = "Cancelada";
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Compra cancelada; el inventario no fue modificado.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task CargarSelectsAsync(CompraCreateViewModel model)
    {
        ViewBag.Proveedores = new SelectList(
            await _context.Proveedores
                .AsNoTracking()
                .Where(proveedor => proveedor.Estado == "Activo")
                .OrderBy(proveedor => proveedor.Nombre)
                .ToListAsync(),
            nameof(Proveedor.Id),
            nameof(Proveedor.Nombre));

        ViewBag.Productos = await _context.Productos
            .AsNoTracking()
            .Include(producto => producto.InventariosPorSucursal)
            .OrderBy(producto => producto.Nombre)
            .ToListAsync();

        ViewBag.Impuestos = await _context.Impuestos
            .AsNoTracking()
            .Where(impuesto => impuesto.Activo)
            .OrderBy(impuesto => impuesto.Nombre)
            .ToListAsync();

        ViewBag.Monedas = (await _context.Monedas.AsNoTracking().Where(moneda => moneda.Activa)
                .OrderBy(moneda => moneda.Codigo).ToListAsync())
            .Select(moneda => new SelectListItem
            {
                Value = moneda.Id.ToString(),
                Text = $"{moneda.Codigo} - {moneda.Nombre} (1 = {moneda.TasaCambioHnl:N6} HNL)",
                Selected = moneda.Id == model.MonedaId
            })
            .ToList();

        ViewBag.MetodosPago = new SelectList(
            await _context.MetodosPago.AsNoTracking().Where(metodo => metodo.Activo)
                .OrderBy(metodo => metodo.Nombre).ToListAsync(),
            nameof(MetodoPago.Id),
            nameof(MetodoPago.Nombre),
            model.MetodoPagoId);

        ViewBag.Sucursales = new SelectList(
            await _context.Sucursales.AsNoTracking().Where(sucursal => sucursal.Activa)
                .OrderBy(sucursal => sucursal.Nombre).ToListAsync(),
            nameof(Sucursal.Id),
            nameof(Sucursal.Nombre),
            model.SucursalId);
    }
}
