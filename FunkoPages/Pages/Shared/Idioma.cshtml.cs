using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace FunkoPages.Pages.Shared
{
    public class IdiomaModel(IOptions<RequestLocalizationOptions> options) : PageModel
    {
        public IActionResult OnGet(string? lang)
        {
            var cultures = options.Value.SupportedCultures ?? [];
            CultureInfo? culture = null;

            if (!string.IsNullOrWhiteSpace(lang))
            {
                try
                {
                    culture = new CultureInfo(lang);

                }
                catch (CultureNotFoundException)
                {
                    culture = null;
                }
            }

            if(culture is null || !cultures.Any(c => c.Name == culture.Name))
            {
                culture = new CultureInfo("es-Es");
            }

            Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

            return Redirect("/");
        }
    }
}
