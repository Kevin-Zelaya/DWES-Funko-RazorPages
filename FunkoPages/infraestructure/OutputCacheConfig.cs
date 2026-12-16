using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.OutputCaching;

namespace FunkoPages.Shared.Infrastructures;

[ExcludeFromCodeCoverage]
public static class OutputCacheConfig
{
    private const int SegundosCaducidad = 60;

    public static IServiceCollection AddOutputCacheConfig(
        this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            options.AddPolicy("funkos", politica => politica
                .Expire(TimeSpan.FromSeconds(SegundosCaducidad))
                .Tag("funkos")
                .SetVaryByHeader("Cookie"));

            options.AddPolicy("categorias", politica => politica
                .Expire(TimeSpan.FromSeconds(SegundosCaducidad))
                .Tag("categorias")
                .SetVaryByHeader("Cookie"));                        

            options.AddPolicy("proveedores", politica => politica
                .Expire(TimeSpan.FromSeconds(SegundosCaducidad))
                .Tag("proveedores")
                .SetVaryByHeader("Cookie"));
        });

        return services;
    }

    public static IApplicationBuilder UseOutputCacheConfig(
        this IApplicationBuilder app)
    {
        app.UseOutputCache();
        return app;
    }
}