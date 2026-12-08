using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class MonedasController : Controller
{
    private readonly ErpContext _context;

    public MonedasController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Monedas.AsNoTracking().OrderBy(moneda => moneda.Codigo).ToListAsync());
    }

    public IActionResult Create()
    {
        return View(new Moneda { TasaCambioHnl = 1m, Activa = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Moneda moneda)
    {
        moneda.Codigo = (moneda.Codigo ?? string.Empty).Trim().ToUpperInvariant();
        moneda.Nombre = (moneda.Nombre ?? string.Empty).Trim();
        moneda.Simbolo = (moneda.Simbolo ?? string.Empty).Trim();

        if (moneda.Codigo == "HNL")
        {
            ModelState.AddModelError(nameof(moneda.Codigo), "HNL ya es la moneda base del sistema.");
        }
        if (await _context.Monedas.AnyAsync(item => item.Codigo == moneda.Codigo))
        {
            ModelState.AddModelError(nameof(moneda.Codigo), "Ya existe una moneda con ese codigo.");
        }

        if (!ModelState.IsValid)
        {
            return View(moneda);
        }

        _context.Monedas.Add(moneda);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Moneda creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var moneda = await _context.Monedas.FindAsync(id);
        return moneda == null ? NotFound() : View(moneda);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Moneda input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        var moneda = await _context.Monedas.FindAsync(id);
        if (moneda == null)
        {
            return NotFound();
        }

        input.Codigo = (input.Codigo ?? string.Empty).Trim().ToUpperInvariant();
        input.Nombre = (input.Nombre ?? string.Empty).Trim();
        input.Simbolo = (input.Simbolo ?? string.Empty).Trim();

        if (id == 1 && input.Codigo != "HNL")
        {
            ModelState.AddModelError(nameof(input.Codigo), "No se puede cambiar el codigo de la moneda base.");
        }
        if (id != 1 && input.Codigo == "HNL")
        {
            ModelState.AddModelError(nameof(input.Codigo), "HNL ya es la moneda base del sistema.");
        }
        if (await _context.Monedas.AnyAsync(item => item.Id != id && item.Codigo == input.Codigo))
        {
            ModelState.AddModelError(nameof(input.Codigo), "Ya existe una moneda con ese codigo.");
        }
        if (id == 1 && (!input.Activa || input.TasaCambioHnl != 1m))
        {
            ModelState.AddModelError(string.Empty, "La moneda base HNL debe permanecer activa con tasa 1.");
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        moneda.Codigo = id == 1 ? "HNL" : input.Codigo;
        moneda.Nombre = input.Nombre;
        moneda.Simbolo = input.Simbolo;
        moneda.TasaCambioHnl = id == 1 ? 1m : input.TasaCambioHnl;
        moneda.Activa = id == 1 || input.Activa;
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Moneda actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
