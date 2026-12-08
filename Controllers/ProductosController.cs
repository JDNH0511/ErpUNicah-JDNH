using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ProductosController : Controller
{
    private readonly ErpContext _context;

    public ProductosController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var productos = await _context.Productos
            .AsNoTracking()
            .Include(producto => producto.Impuesto)
            .Include(producto => producto.InventariosPorSucursal)
            .ThenInclude(inventario => inventario.Sucursal)
            .OrderBy(producto => producto.Nombre)
            .ToListAsync();

        return View(productos);
    }

    public async Task<IActionResult> Create()
    {
        await CargarImpuestosAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        if (await CodigoExisteAsync(producto.Codigo))
        {
            ModelState.AddModelError(nameof(Producto.Codigo), "Ya existe un producto con este codigo.");
        }

        var impuesto = await _context.Impuestos
            .FirstOrDefaultAsync(item => item.Id == producto.ImpuestoId && item.Activo);
        if (impuesto == null)
        {
            ModelState.AddModelError(nameof(Producto.ImpuestoId), "Seleccione un impuesto activo.");
        }

        if (!ModelState.IsValid)
        {
            await CargarImpuestosAsync();
            return View(producto);
        }

        producto.Exento = impuesto!.Tasa == 0;
        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        var idsSucursales = await _context.Sucursales
            .Select(sucursal => sucursal.Id)
            .ToListAsync();
        _context.InventariosPorSucursal.AddRange(idsSucursales.Select(sucursalId =>
            new InventarioSucursal { ProductoId = producto.Id, SucursalId = sucursalId }));
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Mensaje"] = "Producto creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return NotFound();
        }

        await CargarImpuestosAsync(includeInactive: true);
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Producto producto)
    {
        if (id != producto.Id)
        {
            return NotFound();
        }

        if (await CodigoExisteAsync(producto.Codigo, producto.Id))
        {
            ModelState.AddModelError(nameof(Producto.Codigo), "Ya existe otro producto con este codigo.");
        }

        var impuesto = await _context.Impuestos
            .FirstOrDefaultAsync(item => item.Id == producto.ImpuestoId);
        if (impuesto == null)
        {
            ModelState.AddModelError(nameof(Producto.ImpuestoId), "Seleccione un impuesto valido.");
        }

        if (!ModelState.IsValid)
        {
            await CargarImpuestosAsync(includeInactive: true);
            return View(producto);
        }

        try
        {
            producto.Exento = impuesto!.Tasa == 0;
            _context.Update(producto);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Productos.AnyAsync(item => item.Id == producto.Id))
            {
                return NotFound();
            }

            throw;
        }

        TempData["Mensaje"] = "Producto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .AsNoTracking()
            .Include(item => item.InventariosPorSucursal)
            .ThenInclude(inventario => inventario.Sucursal)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto != null)
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Producto eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    private Task<bool> CodigoExisteAsync(string codigo, int? idExcluir = null)
    {
        var codigoNormalizado = (codigo ?? string.Empty).Trim();
        return _context.Productos.AnyAsync(producto =>
            producto.Codigo == codigoNormalizado &&
            (!idExcluir.HasValue || producto.Id != idExcluir.Value));
    }

    private async Task CargarImpuestosAsync(bool includeInactive = false)
    {
        var impuestos = _context.Impuestos.AsNoTracking().AsQueryable();
        if (!includeInactive)
        {
            impuestos = impuestos.Where(impuesto => impuesto.Activo);
        }

        ViewBag.Impuestos = new SelectList(
            await impuestos.OrderBy(impuesto => impuesto.Nombre).ToListAsync(),
            nameof(Impuesto.Id),
            nameof(Impuesto.Nombre));
    }
}
