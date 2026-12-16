using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.OutputCaching;

namespace FunkoPages.Shared.Infrastructures;

[ExcludeFromCodeCoverage]
public static class OutputCacheConfig
{
    private const int SegundosCaducidad = 60;
    private const string Etiqueta = "productos";

    public static IServiceCollection AddOutputCacheConfig(
        this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            options.AddPolicy(Etiqueta, politica => politica
                .Expire(TimeSpan.FromSeconds(SegundosCaducidad))
                .Tag(Etiqueta)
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