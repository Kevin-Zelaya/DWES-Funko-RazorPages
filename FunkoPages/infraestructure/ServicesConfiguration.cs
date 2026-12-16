using System.Diagnostics.CodeAnalysis;
using Serilog;
using FunkoPages.Shared.Infrastructures;


[ExcludeFromCodeCoverage]
public static class ServicesConfiguration
{
    public static IServiceCollection AddServices(
        this IServiceCollection services)
    {
        Log.Information("Configurando servicios...");
        services.AddScoped<IFunkoService, FunkoService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICache, RedisCache>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<OutputCacheService>();
        Log.Information("Servicios configurados correctamente.");
        return services;
    }
}