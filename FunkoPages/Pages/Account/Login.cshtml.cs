using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[AllowAnonymous]
public class LoginModel(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IValidator<LoginInput> validator) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public void OnGet(string? returnUrl = null)
    {
        Input.ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var valid = await validator.ValidateAsync(Input);
        if (!ModelState.IsValid)
            return Page();

        var usuario = await userManager.FindByEmailAsync(Input.Email);

        if (usuario is null || usuario.UserName is null)
        {
            ModelState.AddModelError(
                string.Empty,
                "El correo o la contraseña no son correctos.");

            return Page();
        }

        var resultado = await signInManager.PasswordSignInAsync(
            usuario.UserName,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            if (Url.IsLocalUrl(Input.ReturnUrl))
                return Redirect(Input.ReturnUrl!);

            return RedirectToPage("/Funkos/Catalogo");
        }

        ModelState.AddModelError(
            string.Empty,
            resultado.IsLockedOut
                ? "Tu cuenta está bloqueada temporalmente."
                : "El correo o la contraseña no son correctos.");

        return Page();
    }
}
