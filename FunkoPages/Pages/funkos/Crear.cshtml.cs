using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoPages.Pages.funkos
{
    [Authorize(Roles = "admin")]
    public class CrearModel(
        IFunkoService _funkoService,
        ISupplierService _supplierService,
        ICategoryService _categoryService,
        IValidator<FunkoViewModel> validador
    ) : PageModel
    {
        [BindProperty]
        public FunkoViewModel Formulario {get ; set;} = new();
        private async Task CargarDatosAsync()
        {
            var cresponse = _categoryService.GetAllCategoriesAsync();
            var sresponse = _supplierService.GetAllSuppliersAsync();

            await Task.WhenAll(cresponse, sresponse);

            Formulario.Categories = cresponse.Result.Value;
            Formulario.Suppliers = sresponse.Result.Value;
        }
        public async Task OnGetAsync()
        {
            // Obtener proveedores y categorías
            await CargarDatosAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var resultado = await validador.ValidateAsync(Formulario);
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                await CargarDatosAsync();
                return Page();
            }
            // aplicamos la imagen
            var toSave = Formulario.ToCreate();
            // creamo antes de modificar la foto
            var created = await _funkoService.CreateFunkoAsync(toSave);
            if (created.IsFailure)
            {
                TempData["Error"] = "Error al crear el funko:"+" "+created.Error.Message;
                return Page();
            }
            if(Formulario.ImageFile is not null)
            {
                var imagenResponse = await AplicaImagenAsync(created.Value.Id);
                if(!imagenResponse) TempData["Error"] = "Imagen no agregada, se asignara una por defecto";
            }
            TempData["Exito"] = $"Funko {created.Value.Name} creado correctamente.";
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
