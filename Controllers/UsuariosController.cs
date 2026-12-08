using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

[Authorize(Roles = "Admin")]
public class UsuariosController(
    ErpContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : Controller
{
    private static readonly string[] RolesDisponibles = ["Admin", "Empleado"];

    public async Task<IActionResult> Index()
    {
        var users = await userManager.Users
            .AsNoTracking()
            .OrderBy(user => user.NombreCompleto)
            .ThenBy(user => user.Email)
            .ToListAsync();
        var adminIds = (await userManager.GetUsersInRoleAsync("Admin"))
            .Select(user => user.Id)
            .ToHashSet(StringComparer.Ordinal);
        var employeeIds = (await userManager.GetUsersInRoleAsync("Empleado"))
            .Select(user => user.Id)
            .ToHashSet(StringComparer.Ordinal);

        var model = users.Select(user => new UsuarioListItemViewModel
        {
            Id = user.Id,
            NombreCompleto = user.NombreCompleto,
            Correo = user.Email ?? string.Empty,
            Rol = adminIds.Contains(user.Id)
                ? "Admin"
                : employeeIds.Contains(user.Id) ? "Empleado" : "Sin rol",
            Activo = user.Activo
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        CargarRoles();
        return View(new UsuarioCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioCreateViewModel model)
    {
        if (!await roleManager.RoleExistsAsync(model.Rol))
        {
            ModelState.AddModelError(nameof(model.Rol), "El rol seleccionado no existe.");
        }

        if (!ModelState.IsValid)
        {
            CargarRoles(model.Rol);
            return View(model);
        }

        var email = model.Correo.Trim();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            NombreCompleto = model.NombreCompleto.Trim(),
            Activo = true,
            LockoutEnabled = true
        };

        var createResult = await userManager.CreateAsync(user, model.Contrasena);
        if (!createResult.Succeeded)
        {
            AgregarErrores(createResult);
            CargarRoles(model.Rol);
            return View(model);
        }

        var addRoleResult = await userManager.AddToRoleAsync(user, model.Rol);
        if (!addRoleResult.Succeeded)
        {
            AgregarErrores(addRoleResult);
            var deleteResult = await userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                AgregarErrores(deleteResult);
            }

            CargarRoles(model.Rol);
            return View(model);
        }

        TempData["Mensaje"] = "El usuario se creo correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var userRoles = await userManager.GetRolesAsync(user);
        var model = new UsuarioEditViewModel
        {
            Id = user.Id,
            NombreCompleto = user.NombreCompleto,
            Correo = user.Email ?? string.Empty,
            Rol = userRoles.Contains("Admin", StringComparer.Ordinal) ? "Admin" : "Empleado",
            Activo = user.Activo
        };

        CargarRoles(model.Rol);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UsuarioEditViewModel model)
    {
        var user = await userManager.FindByIdAsync(model.Id);
        if (user is null)
        {
            return NotFound();
        }

        if (!await roleManager.RoleExistsAsync(model.Rol))
        {
            ModelState.AddModelError(nameof(model.Rol), "El rol seleccionado no existe.");
        }

        var existingRoles = await userManager.GetRolesAsync(user);
        var isAdmin = existingRoles.Contains("Admin", StringComparer.Ordinal);
        if (user.Id == userManager.GetUserId(User) && (!model.Activo || model.Rol != "Admin"))
        {
            ModelState.AddModelError(string.Empty, "No puede desactivar ni quitar el rol Admin de su propia cuenta.");
        }
        else if (isAdmin && user.Activo && (!model.Activo || model.Rol != "Admin"))
        {
            var otherActiveAdmins = (await userManager.GetUsersInRoleAsync("Admin"))
                .Count(admin => admin.Id != user.Id && admin.Activo);
            if (otherActiveAdmins == 0)
            {
                ModelState.AddModelError(string.Empty, "Debe quedar al menos un administrador activo.");
            }
        }

        if (!ModelState.IsValid)
        {
            CargarRoles(model.Rol);
            return View(model);
        }

        await using var transaction = await context.Database.BeginTransactionAsync();

        user.NombreCompleto = model.NombreCompleto.Trim();
        user.Email = model.Correo.Trim();
        user.UserName = model.Correo.Trim();
        user.Activo = model.Activo;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AgregarErrores(updateResult);
            CargarRoles(model.Rol);
            return View(model);
        }

        if (!existingRoles.Contains(model.Rol, StringComparer.Ordinal))
        {
            var addRoleResult = await userManager.AddToRoleAsync(user, model.Rol);
            if (!addRoleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AgregarErrores(addRoleResult);
                CargarRoles(model.Rol);
                return View(model);
            }
        }

        var rolesToRemove = existingRoles
            .Where(role => !string.Equals(role, model.Rol, StringComparison.Ordinal))
            .ToArray();
        if (rolesToRemove.Length > 0)
        {
            var removeRolesResult = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeRolesResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AgregarErrores(removeRolesResult);
                CargarRoles(model.Rol);
                return View(model);
            }
        }

        await transaction.CommitAsync();
        TempData["Mensaje"] = "El usuario se actualizo correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return View(new CambiarContrasenaViewModel
        {
            Id = user.Id,
            Correo = user.Email ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(CambiarContrasenaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await userManager.FindByIdAsync(model.Id);
        if (user is null)
        {
            return NotFound();
        }

        model.Correo = user.Email ?? string.Empty;
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var resetResult = await userManager.ResetPasswordAsync(user, token, model.Contrasena);
        if (!resetResult.Succeeded)
        {
            AgregarErrores(resetResult);
            return View(model);
        }

        TempData["Mensaje"] = "La contrasena se cambio correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private void CargarRoles(string? selectedRole = null)
    {
        ViewBag.Roles = new SelectList(RolesDisponibles, selectedRole);
    }

    private void AgregarErrores(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
