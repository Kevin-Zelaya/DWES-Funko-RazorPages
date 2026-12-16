using System.Diagnostics.CodeAnalysis;
using System.Globalization; // TODO: falta localización para los inicios
using Microsoft.AspNetCore.Localization;

[ExcludeFromCodeCoverage]
public static class LocalizationConfig
{
    
    public static IServiceCollection AddAppLocalization(this IServiceCollection services)
    {
        services.AddLocalization();

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var cultures = new[]
            {
                new CultureInfo("es-ES"),
                new CultureInfo("en-US"),
                new CultureInfo("de-DE")
            };

            options.DefaultRequestCulture = new RequestCulture("es-ES");
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;

            options.ApplyCurrentCultureToResponseHeaders = true;

            var queryProvider = new QueryStringRequestCultureProvider
            {
                QueryStringKey = "lang",
                UIQueryStringKey = "lang"
            };

            options.RequestCultureProviders = new List<IRequestCultureProvider>
            {
                queryProvider,
                new CookieRequestCultureProvider(),
                new AcceptLanguageHeaderRequestCultureProvider()
            };
        });

        return services;

    }

    public static IApplicationBuilder UseAppLocalization(this IApplicationBuilder app)
    {
        app.UseRequestLocalization();
        return app;
    }
}