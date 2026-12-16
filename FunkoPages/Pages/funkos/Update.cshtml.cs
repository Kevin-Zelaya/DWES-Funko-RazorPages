using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FunkoPages.Shared.Infrastructures;

namespace FunkoPages.Pages.funkos
{

[Authorize(Roles = "admin")]    
public class UpdateModel(
    IFunkoService _funkoService,
    ISupplierService _supplierService,
    ICategoryService _categoryService,
    OutputCacheService _outputCacheService,
    IValidator<FunkoViewModel> validador) : PageModel
{
        [BindProperty]
        public FunkoViewModel Formulario { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(long id)
        {
            var funko = await _funkoService.GetFunkoByIdAsync(id);

            if (funko.IsFailure)
            {
                TempData["Error"] = funko.Error;
                return RedirectToPage("/funkos/Catalogo");
            }

            Formulario = funko.Value.ToViewModel();

            await CargarOpcionesAsync();

            return Page();
        }

        private async Task CargarOpcionesAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var suppliers = await _supplierService.GetAllSuppliersAsync();

            Formulario.Categories = categories.Value;
            Formulario.Suppliers = suppliers.Value;
        }
        public async Task<IActionResult> OnPostAsync(long id)
        {
            if (id != Formulario.Id)
                return BadRequest();

            var resultado = await validador.ValidateAsync(Formulario);

            foreach (var error in resultado.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            if (!ModelState.IsValid)
            {
                await CargarOpcionesAsync();
                return Page();
            }

            // Actualizar todos los datos excepto imagen
            var request = Formulario.ToUpdateCompleteRequest();

            var updated = await _funkoService.UpdateFunkoCompleteAsync(
                id,
                request
            );

            if (updated.IsFailure)
            {
                TempData["Error"] = updated.Error.Message;
                await CargarOpcionesAsync();
                return Page();
            }

            // Actualizar imagen independientemente
            if (Formulario.ImageFile is not null)
            {
                var imagenResponse = await AplicaImagenAsync(id);

                if (!imagenResponse)
                    TempData["ErrorImagen"] = "No se pudo actualizar la imagen.";
            }
            await _outputCacheService.InvalidarCacheAsync("funkos");
            TempData["Exito"] = $"Funko {updated.Value.Name} actualizado correctamente.";
            return RedirectToPage("/funkos/Catalogo");
    }

        private async Task<bool> AplicaImagenAsync(long id)
        {
            if (Formulario.ImageFile is null)
            {
                return true;
            }

            var resultado = await _funkoService.UpdateImageFromFunkoAsync(id, Formulario.ImageFile);
            if (!resultado.IsSuccess)
            {
                ModelState.AddModelError(nameof(Formulario.ImageFile), "Error al procesar la imagen");
                return false;
            }
            return true;
        }
    }
}