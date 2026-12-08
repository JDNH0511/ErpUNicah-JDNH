using ErpUnicah.Models;
using Microsoft.AspNetCore.Identity;

namespace ErpUnicah.Data;

public static class IdentitySeeder
{
    private static readonly string[] Roles = ["Admin", "Empleado"];

    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in Roles)
        {
            if (await roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo crear el rol {role}: {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
            }
        }

        var administrators = await userManager.GetUsersInRoleAsync("Admin");
        if (administrators.Any(user => user.Activo))
        {
            return;
        }

        if (administrators.Count > 0)
        {
            throw new InvalidOperationException(
                "No hay administradores activos. Active una cuenta Admin antes de iniciar el ERP.");
        }

        var email = configuration["ERP_ADMIN_EMAIL"]?.Trim();
        var password = configuration["ERP_ADMIN_PASSWORD"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "No hay usuarios Admin. Configure las variables de entorno ERP_ADMIN_EMAIL y ERP_ADMIN_PASSWORD para crear el administrador inicial.");
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                NombreCompleto = configuration["ERP_ADMIN_NAME"]?.Trim() is { Length: > 0 } name
                    ? name
                    : "Administrador",
                Activo = true,
                LockoutEnabled = true
            };

            var createResult = await userManager.CreateAsync(admin, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo crear el administrador inicial: {string.Join("; ", createResult.Errors.Select(error => error.Description))}");
            }
        }
        else if (!admin.Activo)
        {
            throw new InvalidOperationException(
                "La cuenta indicada para el administrador inicial esta inactiva. Active la cuenta antes de iniciar el ERP.");
        }

        var addRoleResult = await userManager.AddToRoleAsync(admin, "Admin");
        if (!addRoleResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"No se pudo asignar el rol Admin: {string.Join("; ", addRoleResult.Errors.Select(error => error.Description))}");
        }
    }
}
