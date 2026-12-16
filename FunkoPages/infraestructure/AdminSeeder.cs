using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Identity;
[ExcludeFromCodeCoverage]
public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<AppUser>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<long>>>();

        const string email = "sergiogtf7@gmail.com";
        const string password = "Kevinelmejor3@";
        const string role = "admin";

        // Crear rol si no existe.
        if (!await roleManager.RoleExistsAsync(role))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole<long>(role));

            if (!roleResult.Succeeded)
                throw new Exception(string.Join(", ",
                    roleResult.Errors.Select(e => e.Description)));
        }

        // Buscar administrador.
        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new AppUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }

        // Asignar rol si todavía no lo tiene.
        if (!await userManager.IsInRoleAsync(admin, role))
        {
            var result = await userManager.AddToRoleAsync(admin, role);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }
    }
}