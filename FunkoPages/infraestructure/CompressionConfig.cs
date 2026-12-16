using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;

namespace FunkoPages.Shared.Infrastructures;
[ExcludeFromCodeCoverage]
public static class CompressionConfig
{
    public static IServiceCollection AddResponseCompressionConfig(
        this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
            options.EnableForHttps = true;
        });

        services.Configure<BrotliCompressionProviderOptions>(options =>
            options.Level = CompressionLevel.Fastest);

        services.Configure<GzipCompressionProviderOptions>(options =>
            options.Level = CompressionLevel.Fastest);

        return services;
    }

    public static IApplicationBuilder UseResponseCompressionConfig(
        this IApplicationBuilder app)
    {
        app.UseResponseCompression();
        return app;
    }
}