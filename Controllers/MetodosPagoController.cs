using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class MetodosPagoController : Controller
{
    private readonly ErpContext _context;

    public MetodosPagoController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.MetodosPago.AsNoTracking().OrderBy(metodo => metodo.Nombre).ToListAsync());
    }

    public IActionResult Create()
    {
        return View(new MetodoPago());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MetodoPago metodo)
    {
        metodo.Nombre = (metodo.Nombre ?? string.Empty).Trim();
        if (await _context.MetodosPago.AnyAsync(item => item.Nombre == metodo.Nombre))
        {
            ModelState.AddModelError(nameof(metodo.Nombre), "Ya existe un metodo de pago con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(metodo);
        }

        _context.MetodosPago.Add(metodo);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Metodo de pago creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var metodo = await _context.MetodosPago.FindAsync(id);
        return metodo == null ? NotFound() : View(metodo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MetodoPago input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        input.Nombre = (input.Nombre ?? string.Empty).Trim();
        if (await _context.MetodosPago.AnyAsync(item => item.Id != id && item.Nombre == input.Nombre))
        {
            ModelState.AddModelError(nameof(input.Nombre), "Ya existe un metodo de pago con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var metodo = await _context.MetodosPago.FindAsync(id);
        if (metodo == null)
        {
            return NotFound();
        }

        metodo.Nombre = input.Nombre;
        metodo.Activo = input.Activo;
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Metodo de pago actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
