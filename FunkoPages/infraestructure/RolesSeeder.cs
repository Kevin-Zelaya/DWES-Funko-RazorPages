
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Identity;
[ExcludeFromCodeCoverage]
public static class RoleSeeder
{
    private static readonly string[] Roles =
    [
        "admin",
        "user"
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<long>>>();

        foreach (var role in Roles)
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;

            var result = await roleManager.CreateAsync(
                new IdentityRole<long>(role));

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Error creando el rol '{role}': {errors}");
            }
        }
    }
}
