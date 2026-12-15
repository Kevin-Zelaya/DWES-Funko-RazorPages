
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize]
public class MiCuentaModel(
    UserManager<AppUser> userManager) : PageModel
{
    [BindProperty]
    public string PasswordActual { get; set; } = string.Empty;

    [BindProperty]
    public string PasswordNueva { get; set; } = string.Empty;

    [BindProperty]
    public string ConfirmarPassword { get; set; } = string.Empty;

    public AppUser? Usuario { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Usuario = await userManager.GetUserAsync(User);

        if (Usuario is null)
            return RedirectToPage("/Account/Login");

        return Page();
    }

    public async Task<IActionResult> OnPostCambiarPasswordAsync()
    {
        if (string.IsNullOrWhiteSpace(PasswordActual) ||
            string.IsNullOrWhiteSpace(PasswordNueva) ||
            string.IsNullOrWhiteSpace(ConfirmarPassword))
        {
            ModelState.AddModelError(string.Empty,
                "Todos los campos son obligatorios.");
        }

        if (PasswordNueva != ConfirmarPassword)
        {
            ModelState.AddModelError(nameof(ConfirmarPassword),
                "Las contraseñas nuevas no coinciden.");
        }

        if (!ModelState.IsValid)
        {
            Usuario = await userManager.GetUserAsync(User);
            return Page();
        }

        var usuario = await userManager.GetUserAsync(User);

        if (usuario is null)
            return RedirectToPage("/Account/Login");

        var resultado = await userManager.ChangePasswordAsync(
            usuario,
            PasswordActual,
            PasswordNueva
        );

        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            Usuario = usuario;
            return Page();
        }

        TempData["Exito"] = "Tu contraseña se ha cambiado correctamente.";

        return RedirectToPage();
    }
}
