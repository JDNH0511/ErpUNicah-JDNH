using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ImpuestosController : Controller
{
    private readonly ErpContext _context;

    public ImpuestosController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var impuestos = await _context.Impuestos
            .AsNoTracking()
            .OrderBy(impuesto => impuesto.Nombre)
            .ToListAsync();

        return View(impuestos);
    }

    public IActionResult Create()
    {
        return View(new Impuesto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Impuesto impuesto)
    {
        impuesto.Nombre = (impuesto.Nombre ?? string.Empty).Trim();
        if (await _context.Impuestos.AnyAsync(item => item.Nombre == impuesto.Nombre))
        {
            ModelState.AddModelError(nameof(Impuesto.Nombre), "Ya existe un impuesto con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(impuesto);
        }

        _context.Impuestos.Add(impuesto);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Impuesto creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var impuesto = await _context.Impuestos
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return impuesto == null ? NotFound() : View(impuesto);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var impuesto = await _context.Impuestos.FindAsync(id);
        return impuesto == null ? NotFound() : View(impuesto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Impuesto impuesto)
    {
        if (id != impuesto.Id)
        {
            return NotFound();
        }

        impuesto.Nombre = (impuesto.Nombre ?? string.Empty).Trim();
        if (await _context.Impuestos.AnyAsync(item =>
                item.Nombre == impuesto.Nombre && item.Id != impuesto.Id))
        {
            ModelState.AddModelError(nameof(Impuesto.Nombre), "Otro impuesto ya utiliza este nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(impuesto);
        }

        _context.Update(impuesto);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Impuesto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var impuesto = await _context.Impuestos
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (impuesto == null)
        {
            return NotFound();
        }

        ViewBag.ProductosAsociados = await _context.Productos.CountAsync(producto => producto.ImpuestoId == id);
        return View(impuesto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var impuesto = await _context.Impuestos.FindAsync(id);
        if (impuesto == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (await _context.Productos.AnyAsync(producto => producto.ImpuestoId == id))
        {
            TempData["Error"] = "No se puede eliminar: hay productos que utilizan este impuesto. Desactivelo en su lugar.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _context.Impuestos.Remove(impuesto);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Impuesto eliminado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
