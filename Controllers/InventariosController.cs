using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class InventariosController : Controller
{
    private readonly ErpContext _context;

    public InventariosController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? sucursalId)
    {
        await CargarSucursalesAsync(sucursalId);
        var inventarios = _context.InventariosPorSucursal
            .AsNoTracking()
            .Include(inventario => inventario.Producto)
            .Include(inventario => inventario.Sucursal)
            .AsQueryable();

        if (sucursalId.HasValue)
        {
            inventarios = inventarios.Where(inventario => inventario.SucursalId == sucursalId.Value);
        }

        return View(await inventarios
            .OrderBy(inventario => inventario.Sucursal!.Nombre)
            .ThenBy(inventario => inventario.Producto!.Nombre)
            .ToListAsync());
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var inventario = await _context.InventariosPorSucursal
            .AsNoTracking()
            .Include(item => item.Producto)
            .Include(item => item.Sucursal)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (inventario == null)
        {
            return NotFound();
        }

        return View(new InventarioSucursalViewModel
        {
            Id = inventario.Id,
            Producto = inventario.Producto?.Nombre ?? string.Empty,
            Sucursal = inventario.Sucursal?.Nombre ?? string.Empty,
            SucursalId = inventario.SucursalId,
            Existencia = inventario.Existencia,
            ExistenciaMinima = inventario.ExistenciaMinima
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InventarioSucursalViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var inventario = await _context.InventariosPorSucursal.FindAsync(id);
        if (inventario == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            var datos = await _context.InventariosPorSucursal
                .AsNoTracking()
                .Where(item => item.Id == id)
                .Select(item => new { Producto = item.Producto!.Nombre, Sucursal = item.Sucursal!.Nombre, item.SucursalId })
                .FirstAsync();
            model.Producto = datos.Producto;
            model.Sucursal = datos.Sucursal;
            model.SucursalId = datos.SucursalId;
            return View(model);
        }

        inventario.Existencia = model.Existencia;
        inventario.ExistenciaMinima = model.ExistenciaMinima;
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Existencia de la sucursal actualizada correctamente.";
        return RedirectToAction(nameof(Index), new { sucursalId = inventario.SucursalId });
    }

    private async Task CargarSucursalesAsync(int? sucursalId)
    {
        ViewBag.Sucursales = new SelectList(
            await _context.Sucursales
                .AsNoTracking()
                .OrderBy(sucursal => sucursal.Nombre)
                .ToListAsync(),
            nameof(Sucursal.Id),
            nameof(Sucursal.Nombre),
            sucursalId);
    }
}
