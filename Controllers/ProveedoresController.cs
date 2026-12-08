using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ProveedoresController : Controller
{
    private readonly ErpContext _context;

    public ProveedoresController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var proveedores = await _context.Proveedores
            .AsNoTracking()
            .Include(proveedor => proveedor.CategoriaProveedor)
            .OrderBy(proveedor => proveedor.Nombre)
            .ToListAsync();

        return View(proveedores);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var proveedor = await _context.Proveedores
            .AsNoTracking()
            .Include(item => item.CategoriaProveedor)
            .FirstOrDefaultAsync(item => item.Id == id);

        return proveedor == null ? NotFound() : View(proveedor);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCategoriasAsync();
        return View(new Proveedor());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Proveedor proveedor)
    {
        proveedor.RTN = (proveedor.RTN ?? string.Empty).Trim();
        if (await _context.Proveedores.AnyAsync(item => item.RTN == proveedor.RTN))
        {
            ModelState.AddModelError(nameof(Proveedor.RTN), "Ya existe un proveedor con este RTN.");
        }

        if (!await _context.CategoriasProveedor.AnyAsync(categoria =>
                categoria.Id == proveedor.CategoriaProveedorId && categoria.Activa))
        {
            ModelState.AddModelError(nameof(Proveedor.CategoriaProveedorId), "Seleccione una categoria activa.");
        }

        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync();
            return View(proveedor);
        }

        _context.Proveedores.Add(proveedor);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Proveedor creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor == null)
        {
            return NotFound();
        }

        await CargarCategoriasAsync(includeInactive: true);
        return View(proveedor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Proveedor proveedor)
    {
        if (id != proveedor.Id)
        {
            return NotFound();
        }

        var existente = await _context.Proveedores.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        proveedor.RTN = (proveedor.RTN ?? string.Empty).Trim();
        if (await _context.Proveedores.AnyAsync(item => item.RTN == proveedor.RTN && item.Id != id))
        {
            ModelState.AddModelError(nameof(Proveedor.RTN), "Otro proveedor ya utiliza este RTN.");
        }

        var categoria = await _context.CategoriasProveedor
            .FirstOrDefaultAsync(item => item.Id == proveedor.CategoriaProveedorId);
        if (categoria == null || (!categoria.Activa && categoria.Id != existente.CategoriaProveedorId))
        {
            ModelState.AddModelError(nameof(Proveedor.CategoriaProveedorId), "Seleccione una categoria activa.");
        }

        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync(includeInactive: true);
            return View(proveedor);
        }

        existente.RTN = proveedor.RTN;
        existente.Nombre = proveedor.Nombre;
        existente.CategoriaProveedorId = proveedor.CategoriaProveedorId;
        existente.SitioWeb = proveedor.SitioWeb;
        existente.CorreoElectronico = proveedor.CorreoElectronico;
        existente.Telefono = proveedor.Telefono;
        existente.Direccion = proveedor.Direccion;
        existente.Estado = proveedor.Estado;
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Proveedor actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var proveedor = await _context.Proveedores
            .AsNoTracking()
            .Include(item => item.CategoriaProveedor)
            .FirstOrDefaultAsync(item => item.Id == id);

        return proveedor == null ? NotFound() : View(proveedor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor != null)
        {
            _context.Proveedores.Remove(proveedor);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Proveedor eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCategoriasAsync(bool includeInactive = false)
    {
        var categorias = _context.CategoriasProveedor.AsNoTracking().AsQueryable();
        if (!includeInactive)
        {
            categorias = categorias.Where(categoria => categoria.Activa);
        }

        ViewBag.CategoriasProveedor = new SelectList(
            await categorias.OrderBy(categoria => categoria.Nombre).ToListAsync(),
            nameof(CategoriaProveedor.Id),
            nameof(CategoriaProveedor.Nombre));
    }
}
