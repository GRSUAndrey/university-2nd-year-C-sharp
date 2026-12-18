using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebLabsV06.DAL.Data;
using WebLabsV06.DAL.Entities;

namespace WebLabsV06.Services;

/// <summary>Применяет миграции и создаёт демонстрационные роли и учётные записи.</summary>
public static class DbInitializer
{
    private const string AdminRole = "admin";
    private const string DemoPassword = "123456";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var serviceProvider = scope.ServiceProvider;

        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // В отличие от EnsureCreated, Migrate применяет именно включённые миграции EF Core.
        await context.Database.MigrateAsync();

        if (!await roleManager.RoleExistsAsync(AdminRole))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(AdminRole));
            EnsureSucceeded(roleResult, "Не удалось создать роль admin");
        }

        await EnsureUserAsync(userManager, "user@mail.ru", isAdmin: false);
        var admin = await EnsureUserAsync(userManager, "admin@mail.ru", isAdmin: true);

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, AdminRole);
            EnsureSucceeded(roleResult, "Не удалось назначить пользователю admin@mail.ru роль admin");
        }
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager, string email, bool isAdmin)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, DemoPassword);
            EnsureSucceeded(createResult, $"Не удалось создать пользователя {email}");
        }

        if (isAdmin && !await userManager.IsInRoleAsync(user, AdminRole))
        {
            var addRoleResult = await userManager.AddToRoleAsync(user, AdminRole);
            EnsureSucceeded(addRoleResult, $"Не удалось назначить пользователю {email} роль admin");
        }

        return user;
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"{message}: {errors}");
        }
    }
}
