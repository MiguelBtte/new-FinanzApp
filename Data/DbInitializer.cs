using FinanzApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Data;

// Prepara la base de datos al iniciar la aplicación:
// aplica migraciones, crea roles, el administrador y categorías generales.
public static class DbInitializer
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();

        // 1. Aplicar migraciones pendientes.
        await db.Database.MigrateAsync();

        // 2. Crear los roles si no existen.
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in new[] { UserRole, AdminRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 3. Crear el administrador inicial (solo si está configurado
        //    en User Secrets: Admin:Email y Admin:Password).
        await CreateAdminAsync(services, configuration);

        // 4. Crear categorías generales la primera vez.
        if (!await db.Categories.AnyAsync(c => c.IsGlobal))
        {
            db.Categories.AddRange(
                new Category { Name = "Salario", Type = "Income", IsGlobal = true },
                new Category { Name = "Ventas", Type = "Income", IsGlobal = true },
                new Category { Name = "Otros ingresos", Type = "Income", IsGlobal = true },
                new Category { Name = "Alimentación", Type = "Expense", IsGlobal = true },
                new Category { Name = "Transporte", Type = "Expense", IsGlobal = true },
                new Category { Name = "Vivienda", Type = "Expense", IsGlobal = true },
                new Category { Name = "Servicios", Type = "Expense", IsGlobal = true },
                new Category { Name = "Educación", Type = "Expense", IsGlobal = true },
                new Category { Name = "Salud", Type = "Expense", IsGlobal = true },
                new Category { Name = "Entretenimiento", Type = "Expense", IsGlobal = true },
                new Category { Name = "Otros gastos", Type = "Expense", IsGlobal = true });

            await db.SaveChangesAsync();
        }
    }

    private static async Task CreateAdminAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "Administrador",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException(
                    "No se pudo crear el administrador: " + errors);
            }
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            await userManager.AddToRoleAsync(admin, AdminRole);
        }
    }
}
