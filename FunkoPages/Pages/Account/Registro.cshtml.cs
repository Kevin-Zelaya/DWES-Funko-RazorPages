using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[AllowAnonymous]
public class RegistroModel(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IValidator<RegistroInput> validator) : PageModel
{
    [BindProperty]
    public RegistroInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var valid = await validator.ValidateAsync(Input);
        if (!ModelState.IsValid)
            return Page();

        var usuario = new AppUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            CreatedAt = DateTime.UtcNow
        };

        var resultado = await userManager.CreateAsync(
            usuario,
            Input.Password);

        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return Page();
        }

        // Todo usuario registrado será USER.
        var rolResultado = await userManager.AddToRoleAsync(
            usuario,
            "user");

        if (!rolResultado.Succeeded)
        {
            await userManager.DeleteAsync(usuario);

            foreach (var error in rolResultado.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return Page();
        }

        await signInManager.SignInAsync(usuario, isPersistent: false);

        TempData["Exito"] = "Tu cuenta se ha creado correctamente.";

        return RedirectToPage("/Funkos/Catalogo");
    }
}
