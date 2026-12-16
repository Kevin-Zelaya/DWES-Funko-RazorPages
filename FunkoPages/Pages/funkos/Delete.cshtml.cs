using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FunkoPages.Shared.Infrastructures;

namespace FunkoPages.Pages.funkos
{
    [Authorize(Roles = "admin")]
    public class DeleteModel(
        IFunkoService _funkoService,
    ISupplierService _supplierService,
    OutputCacheService _outputCacheService,
    ICategoryService _categoryService) : PageModel
{
        [BindProperty]
        public FunkoViewModel Formulario { get; set; } = new();
        public async Task<IActionResult> OnGet(long id)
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
            Console.WriteLine($"ID RUTA: {id}");
            Console.WriteLine($"ID FORMULARIO: {Formulario.Id}");
            var respose = await _funkoService.DeleteFunkoAsync(id);
                Console.WriteLine("no elimina =????????????????????");
            if (respose.IsFailure)
            {
                TempData["Error"] = respose.Error.Message;
                return RedirectToPage("/funkos/Catalogo");
            }
            await _outputCacheService.InvalidarCacheAsync("funkos");
            TempData["Exito"] = $"Funko con id {id} eliminado correctamente.";
            return RedirectToPage("/funkos/Catalogo");
        } // TODO: mejorar mensajes y los errores de temp data
    }
}
