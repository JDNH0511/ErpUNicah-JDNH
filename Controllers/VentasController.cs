using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ErpUnicah.Controllers;

public class VentasController : Controller
{
    private readonly ErpContext _context;

    public VentasController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var ventas = await _context.Ventas
            .AsNoTracking()
            .Include(venta => venta.Cliente)
            .Include(venta => venta.Moneda)
            .Include(venta => venta.MetodoPago)
            .Include(venta => venta.Sucursal)
            .OrderByDescending(venta => venta.Fecha)
            .ToListAsync();

        return View(ventas);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venta = await _context.Ventas
            .AsNoTracking()
            .Include(item => item.Cliente)
            .Include(item => item.Moneda)
            .Include(item => item.MetodoPago)
            .Include(item => item.Sucursal)
            .Include(item => item.Detalles)
            .ThenInclude(detalle => detalle.Producto)
            .FirstOrDefaultAsync(item => item.Id == id);

        return venta == null ? NotFound() : View(venta);
    }

    public async Task<IActionResult> Create()
    {
        var model = new VentaCreateViewModel
        {
            Detalles = new List<VentaDetalleInputViewModel> { new() }
        };
        await CargarSelectsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VentaCreateViewModel model)
    {
        var detallesInput = model.Detalles
            .Where(detalle => detalle.ProductoId > 0 && detalle.Cantidad > 0)
            .GroupBy(detalle => detalle.ProductoId)
            .Select(grupo => new VentaDetalleInputViewModel
            {
                ProductoId = grupo.Key,
                Cantidad = grupo.Sum(detalle => detalle.Cantidad)
            })
            .ToList();

        if (detallesInput.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Agregue al menos un producto a la venta.");
        }

        if (!ModelState.IsValid)
        {
            await CargarSelectsAsync(model);
            model.Detalles = detallesInput.Count == 0
                ? new List<VentaDetalleInputViewModel> { new() }
                : detallesInput;
            return View(model);
        }

        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == model.ClienteId);

        if (cliente == null)
        {
            ModelState.AddModelError(nameof(model.ClienteId), "El cliente seleccionado no existe.");
            await CargarSelectsAsync(model);
            model.Detalles = detallesInput;
            return View(model);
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

        var ids = detallesInput.Select(detalle => detalle.ProductoId).ToList();
        var productos = await _context.Productos
            .Include(producto => producto.Impuesto)
            .Where(producto => ids.Contains(producto.Id))
            .ToDictionaryAsync(producto => producto.Id);
        var inventarios = sucursal == null
            ? new Dictionary<int, InventarioSucursal>()
            : await _context.InventariosPorSucursal
                .Where(inventario => inventario.SucursalId == sucursal.Id && ids.Contains(inventario.ProductoId))
                .ToDictionaryAsync(inventario => inventario.ProductoId);

        foreach (var detalle in detallesInput)
        {
            if (!productos.TryGetValue(detalle.ProductoId, out var producto))
            {
                ModelState.AddModelError(string.Empty, "Uno de los productos seleccionados ya no existe.");
                await CargarSelectsAsync(model);
                model.Detalles = detallesInput;
                return View(model);
            }

            if (!inventarios.TryGetValue(producto.Id, out var inventario) || inventario.Existencia < detalle.Cantidad)
            {
                ModelState.AddModelError(string.Empty,
                    $"No hay existencia suficiente de {producto.Nombre} en {sucursal?.Nombre ?? "la sucursal seleccionada"}. " +
                    $"Disponible: {inventario?.Existencia ?? 0}, solicitado: {detalle.Cantidad}.");
            }

            if (producto.Impuesto == null)
            {
                ModelState.AddModelError(string.Empty, $"El producto {producto.Nombre} no tiene un impuesto configurado.");
            }
        }

        if (!ModelState.IsValid || moneda == null || metodoPago == null || sucursal == null)
        {
            await CargarSelectsAsync(model);
            model.Detalles = detallesInput;
            return View(model);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var fecha = DateTime.Now;
        var cantidadVentas = await _context.Ventas.CountAsync();
        var numeroFactura = $"FAC-{fecha:yyyyMMdd}-{cantidadVentas + 1:0000}";

        var venta = new Venta
        {
            NumeroFactura = numeroFactura,
            Fecha = fecha,
            ClienteId = cliente.Id,
            MonedaId = moneda.Id,
            TasaCambio = moneda.TasaCambioHnl,
            MetodoPagoId = metodoPago.Id,
            SucursalId = sucursal.Id
        };

        foreach (var detalleInput in detallesInput)
        {
            var producto = productos[detalleInput.ProductoId];
            var precioUnitario = decimal.Round(producto.Precio / moneda.TasaCambioHnl, 2);
            var subtotalLinea = precioUnitario * detalleInput.Cantidad;
            var tasaImpuesto = producto.Impuesto!.Tasa;

            venta.Detalles.Add(new VentaDetalle
            {
                ProductoId = producto.Id,
                Cantidad = detalleInput.Cantidad,
                PrecioUnitario = precioUnitario,
                Exento = tasaImpuesto == 0,
                TasaImpuesto = tasaImpuesto,
                Subtotal = subtotalLinea
            });

            inventarios[producto.Id].Existencia -= detalleInput.Cantidad;
            venta.Subtotal += subtotalLinea;
            venta.Isv += Math.Round(subtotalLinea * tasaImpuesto / 100m, 2);
        }

        venta.Total = venta.Subtotal + venta.Isv;
        _context.Ventas.Add(venta);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Mensaje"] = $"Venta registrada. Factura {venta.NumeroFactura}.";
        return RedirectToAction(nameof(Details), new { id = venta.Id });
    }

    [HttpGet]
    public async Task<IActionResult> FacturaPdf(int id)
    {
        var venta = await _context.Ventas
            .AsNoTracking()
            .Include(item => item.Cliente)
            .Include(item => item.Moneda)
            .Include(item => item.MetodoPago)
            .Include(item => item.Sucursal)
            .Include(item => item.Detalles)
            .ThenInclude(detalle => detalle.Producto)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (venta == null)
        {
            return NotFound();
        }

        var pdf = GenerarFacturaPdf(venta);
        return File(pdf, "application/pdf", $"{venta.NumeroFactura}.pdf");
    }

    private async Task CargarSelectsAsync(VentaCreateViewModel model)
    {
        ViewBag.Clientes = new SelectList(
            await _context.Clientes
                .AsNoTracking()
                .Where(cliente => cliente.Activo)
                .OrderBy(cliente => cliente.Nombre)
                .ToListAsync(),
            nameof(Cliente.Id),
            nameof(Cliente.Nombre));

        ViewBag.Productos = await _context.Productos
            .AsNoTracking()
            .Include(producto => producto.Impuesto)
            .Include(producto => producto.InventariosPorSucursal)
            .OrderBy(producto => producto.Nombre)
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

    private static byte[] GenerarFacturaPdf(Venta venta)
    {
        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(text => text.FontSize(10));

                page.Header().Column(column =>
                {
                    column.Item().Text("ERP UNICAH")
                        .FontSize(20)
                        .SemiBold()
                        .FontColor(Colors.Blue.Medium);
                    column.Item().Text("FACTURA");
                    column.Item().Text($"Numero: {venta.NumeroFactura}");
                    column.Item().Text($"Fecha: {venta.Fecha:dd/MM/yyyy HH:mm}");
                    column.Item().Text($"Sucursal: {venta.Sucursal?.Nombre ?? ""}");
                    column.Item().Text($"Metodo de pago: {venta.MetodoPago?.Nombre ?? ""}");
                    column.Item().Text($"Moneda: {venta.Moneda?.Codigo ?? ""} (1 = {venta.TasaCambio:N6} HNL)");
                });

                page.Content().PaddingVertical(15).Column(column =>
                {
                    column.Item().Text(text =>
                    {
                        text.Span("Cliente: ").SemiBold();
                        text.Span(venta.Cliente?.Nombre ?? "Consumidor");
                    });
                    column.Item().Text(text =>
                    {
                        text.Span("Telefono: ").SemiBold();
                        text.Span(venta.Cliente?.Telefono ?? "");
                    });
                    column.Item().Text(text =>
                    {
                        text.Span("Direccion: ").SemiBold();
                        text.Span(venta.Cliente?.Direccion ?? "");
                    });

                    column.Item().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Producto").SemiBold();
                            header.Cell().AlignRight().Text("Cant.").SemiBold();
                            header.Cell().AlignRight().Text("Precio").SemiBold();
                            header.Cell().AlignRight().Text("Imp.").SemiBold();
                            header.Cell().AlignRight().Text("Subtotal").SemiBold();
                        });

                        foreach (var detalle in venta.Detalles)
                        {
                            table.Cell().Text(detalle.Producto?.Nombre ?? "");
                            table.Cell().AlignRight().Text(detalle.Cantidad.ToString());
                            table.Cell().AlignRight().Text($"{venta.Moneda?.Simbolo} {detalle.PrecioUnitario:N2}");
                            table.Cell().AlignRight().Text($"{detalle.TasaImpuesto:0.##}%");
                            table.Cell().AlignRight().Text($"{venta.Moneda?.Simbolo} {detalle.Subtotal:N2}");
                        }
                    });

                    column.Item().PaddingTop(15).AlignRight().Column(totales =>
                    {
                        totales.Item().Text($"Subtotal: {venta.Moneda?.Simbolo} {venta.Subtotal:N2}");
                        totales.Item().Text($"Impuestos: {venta.Moneda?.Simbolo} {venta.Isv:N2}");
                        totales.Item().Text($"Total: {venta.Moneda?.Simbolo} {venta.Total:N2}")
                            .FontSize(12)
                            .SemiBold();
                        totales.Item().Text($"Equivalente HNL: L {(venta.Total * venta.TasaCambio):N2}");
                    });
                });

                page.Footer().AlignCenter().Text("Gracias por su compra");
            });
        });

        return documento.GeneratePdf();
    }
}
