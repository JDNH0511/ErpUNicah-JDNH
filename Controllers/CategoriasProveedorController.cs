using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class CategoriasProveedorController : Controller
{
    private readonly ErpContext _context;

    public CategoriasProveedorController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categorias = await _context.CategoriasProveedor
            .AsNoTracking()
            .OrderBy(categoria => categoria.Nombre)
            .ToListAsync();

        return View(categorias);
    }

    public IActionResult Create()
    {
        return View(new CategoriaProveedor());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaProveedor categoria)
    {
        categoria.Nombre = (categoria.Nombre ?? string.Empty).Trim();
        if (await _context.CategoriasProveedor.AnyAsync(item => item.Nombre == categoria.Nombre))
        {
            ModelState.AddModelError(nameof(CategoriaProveedor.Nombre), "Ya existe una categoria con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(categoria);
        }

        _context.CategoriasProveedor.Add(categoria);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Categoria creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoria = await _context.CategoriasProveedor.FindAsync(id);
        return categoria == null ? NotFound() : View(categoria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoriaProveedor categoria)
    {
        if (id != categoria.Id)
        {
            return NotFound();
        }

        categoria.Nombre = (categoria.Nombre ?? string.Empty).Trim();
        if (await _context.CategoriasProveedor.AnyAsync(item =>
                item.Nombre == categoria.Nombre && item.Id != categoria.Id))
        {
            ModelState.AddModelError(nameof(CategoriaProveedor.Nombre), "Otra categoria ya utiliza este nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(categoria);
        }

        _context.Update(categoria);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Categoria actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoria = await _context.CategoriasProveedor
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);
        if (categoria == null)
        {
            return NotFound();
        }

        ViewBag.ProveedoresAsociados = await _context.Proveedores.CountAsync(proveedor =>
            proveedor.CategoriaProveedorId == id);
        return View(categoria);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var categoria = await _context.CategoriasProveedor.FindAsync(id);
        if (categoria == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (await _context.Proveedores.AnyAsync(proveedor => proveedor.CategoriaProveedorId == id))
        {
            TempData["Error"] = "No se puede eliminar una categoria asignada a proveedores. Puede desactivarla o reasignar esos proveedores.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _context.CategoriasProveedor.Remove(categoria);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Categoria eliminada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
