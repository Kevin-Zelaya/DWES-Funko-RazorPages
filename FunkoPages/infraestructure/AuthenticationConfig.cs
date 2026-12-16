using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Identity;
[ExcludeFromCodeCoverage]
public static class AuthenticationConfig
{
    public static IServiceCollection AddIdentityConfig(
        this IServiceCollection services)
    {
        services.AddIdentity<AppUser, IdentityRole<long>>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;

            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "FunkoPages.Auth";
            options.Cookie.HttpOnly = true;
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
            options.SlidingExpiration = true;
        });

        return services;
    }
}