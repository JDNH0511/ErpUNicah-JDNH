using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class SucursalesController : Controller
{
    private readonly ErpContext _context;

    public SucursalesController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Sucursales.AsNoTracking().OrderBy(sucursal => sucursal.Nombre).ToListAsync());
    }

    public IActionResult Create()
    {
        return View(new Sucursal());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Sucursal sucursal)
    {
        sucursal.Nombre = (sucursal.Nombre ?? string.Empty).Trim();
        sucursal.Direccion = sucursal.Direccion?.Trim();
        sucursal.Telefono = sucursal.Telefono?.Trim();
        if (await _context.Sucursales.AnyAsync(item => item.Nombre == sucursal.Nombre))
        {
            ModelState.AddModelError(nameof(sucursal.Nombre), "Ya existe una sucursal con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(sucursal);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.Sucursales.Add(sucursal);
        await _context.SaveChangesAsync();
        var productos = await _context.Productos.AsNoTracking().Select(producto => producto.Id).ToListAsync();
        _context.InventariosPorSucursal.AddRange(productos.Select(productoId =>
            new InventarioSucursal { ProductoId = productoId, SucursalId = sucursal.Id }));
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Mensaje"] = "Sucursal creada con inventario inicial en cero.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sucursal = await _context.Sucursales.FindAsync(id);
        return sucursal == null ? NotFound() : View(sucursal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Sucursal input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        input.Nombre = (input.Nombre ?? string.Empty).Trim();
        input.Direccion = input.Direccion?.Trim();
        input.Telefono = input.Telefono?.Trim();
        if (await _context.Sucursales.AnyAsync(item => item.Id != id && item.Nombre == input.Nombre))
        {
            ModelState.AddModelError(nameof(input.Nombre), "Ya existe una sucursal con ese nombre.");
        }
        if (id == 1 && !input.Activa)
        {
            ModelState.AddModelError(nameof(input.Activa), "La sucursal principal debe permanecer activa.");
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var sucursal = await _context.Sucursales.FindAsync(id);
        if (sucursal == null)
        {
            return NotFound();
        }

        sucursal.Nombre = input.Nombre;
        sucursal.Direccion = input.Direccion;
        sucursal.Telefono = input.Telefono;
        sucursal.Activa = input.Activa;
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Sucursal actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
