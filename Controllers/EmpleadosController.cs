using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class EmpleadosController : Controller
{
    private static readonly HashSet<string> ExtensionesFotografia = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private const long TamanoMaximoFotografia = 5 * 1024 * 1024;
    private readonly ErpContext _context;
    private readonly IWebHostEnvironment _environment;

    public EmpleadosController(ErpContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        var empleados = await _context.Empleados
            .AsNoTracking()
            .OrderBy(empleado => empleado.Nombre)
            .ToListAsync();

        return View(empleados);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return empleado == null ? NotFound() : View(empleado);
    }

    public IActionResult Create()
    {
        return View(new Empleado());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Empleado empleado, IFormFile? fotografia)
    {
        empleado.Identidad = (empleado.Identidad ?? string.Empty).Trim();
        if (await _context.Empleados.AnyAsync(item => item.Identidad == empleado.Identidad))
        {
            ModelState.AddModelError(nameof(Empleado.Identidad), "Ya existe un empleado con esta identidad.");
        }

        ValidarFotografia(fotografia);
        if (!ModelState.IsValid)
        {
            return View(empleado);
        }

        if (fotografia != null)
        {
            empleado.Fotografia = await GuardarFotografiaAsync(fotografia);
        }

        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Empleado creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados.FindAsync(id);
        return empleado == null ? NotFound() : View(empleado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Empleado empleado, IFormFile? fotografia)
    {
        if (id != empleado.Id)
        {
            return NotFound();
        }

        var existente = await _context.Empleados.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        empleado.Identidad = (empleado.Identidad ?? string.Empty).Trim();
        if (await _context.Empleados.AnyAsync(item => item.Identidad == empleado.Identidad && item.Id != id))
        {
            ModelState.AddModelError(nameof(Empleado.Identidad), "Otro empleado ya utiliza esta identidad.");
        }

        ValidarFotografia(fotografia);
        empleado.Fotografia = existente.Fotografia;
        if (!ModelState.IsValid)
        {
            return View(empleado);
        }

        var fotografiaAnterior = existente.Fotografia;
        if (fotografia != null)
        {
            existente.Fotografia = await GuardarFotografiaAsync(fotografia);
        }

        existente.Identidad = empleado.Identidad;
        existente.Nombre = empleado.Nombre;
        existente.Direccion = empleado.Direccion;
        existente.Correo = empleado.Correo;
        existente.Telefono = empleado.Telefono;
        existente.Sexo = empleado.Sexo;
        existente.FechaNacimiento = empleado.FechaNacimiento;
        existente.Estado = empleado.Estado;

        await _context.SaveChangesAsync();
        if (fotografia != null && fotografiaAnterior != null)
        {
            EliminarFotografia(fotografiaAnterior);
        }

        TempData["Mensaje"] = "Empleado actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return empleado == null ? NotFound() : View(empleado);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado != null)
        {
            var fotografia = empleado.Fotografia;
            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();
            if (fotografia != null)
            {
                EliminarFotografia(fotografia);
            }

            TempData["Mensaje"] = "Empleado eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    private void ValidarFotografia(IFormFile? fotografia)
    {
        if (fotografia == null)
        {
            return;
        }

        var extension = Path.GetExtension(fotografia.FileName);
        if (!ExtensionesFotografia.Contains(extension))
        {
            ModelState.AddModelError("fotografia", "Use una fotografia JPG, PNG o WEBP.");
        }

        if (fotografia.Length == 0 || fotografia.Length > TamanoMaximoFotografia)
        {
            ModelState.AddModelError("fotografia", "La fotografia debe pesar menos de 5 MB.");
        }
    }

    private async Task<string> GuardarFotografiaAsync(IFormFile fotografia)
    {
        var directorio = Path.Combine(_environment.WebRootPath, "uploads", "empleados");
        Directory.CreateDirectory(directorio);

        var nombreArchivo = $"{Guid.NewGuid():N}{Path.GetExtension(fotografia.FileName).ToLowerInvariant()}";
        var ruta = Path.Combine(directorio, nombreArchivo);
        await using var stream = new FileStream(ruta, FileMode.CreateNew);
        await fotografia.CopyToAsync(stream);

        return $"/uploads/empleados/{nombreArchivo}";
    }

    private void EliminarFotografia(string fotografia)
    {
        var prefijo = "/uploads/empleados/";
        if (!fotografia.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var nombreArchivo = Path.GetFileName(fotografia);
        var ruta = Path.Combine(_environment.WebRootPath, "uploads", "empleados", nombreArchivo);
        if (System.IO.File.Exists(ruta))
        {
            System.IO.File.Delete(ruta);
        }
    }
}
