using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Localization;


namespace FunkoPages.Pages.funkos
{   
    [OutputCache(PolicyName = "funkos")]
    public class CatalogoModel(
        IFunkoService _service,
        ICategoryService _categoryService,
        ISupplierService _supplierService,
        ICartService _cartService
    ) : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? nombre {get; set;}
        [BindProperty(SupportsGet = true)]
        public string? proveedorId {get; set;}
        [BindProperty(SupportsGet = true)]
        public string? categoriaId {get; set;}
        [BindProperty(SupportsGet = true)]
        public string? ordenar {get; set;}   
        [BindProperty(SupportsGet = true)]
        public string? estado { get; set; }
        public IReadOnlyList<FunkoDto> Funkos {get; private set;} = [];
        public IReadOnlyList<CategoryDto> Categorias {get; private set;} = [];
        public IReadOnlyList<SupplierDto> Proveedores {get; private set;} = [];
        public async Task<IActionResult> OnGetAsync()
        {
            // Los administradores pueden consultar todos los Funkos.
            // Los usuarios normales solo consultan los activos.
            var response = User.IsInRole("admin")
                ? await _service.GetAllFunkosForAdminAsync()
                : await _service.GetAllFunkos();

            if (response.IsFailure)
            {
                TempData["Error"] = "No se han podido recuperar los Funkos.";
                return Page();
            }
            var sresponse = await _supplierService.GetAllSuppliersAsync();
            var cResponse = await _categoryService.GetAllCategoriesAsync();
            if (sresponse.IsFailure || cResponse.IsFailure)
            {
                TempData["Error"] = "No se han podido cargar los filtros.";
                return Page();
            }
            var query = response.Value.AsQueryable();
            // Filtro por estado
            if (User.IsInRole("admin"))
            {
                switch (estado)
                {
                    case "Activos":
                        query = query.Where(f => !f.IsDeleted);
                        break;

                    case "Eliminados":
                        query = query.Where(f => f.IsDeleted);
                        break;
                    default:
                        break;
                }
            }
            // Filtro por nombre
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var cnombre = nombre.Trim().ToLower();

                query = query.Where(f =>
                    f.Name.Trim().ToLower().Contains(cnombre));
            }
            // Filtro por proveedor
            if (!string.IsNullOrWhiteSpace(proveedorId))
            {
                query = query.Where(f => f.Supplier.Id == proveedorId);
            }
            // Filtro por categoría
            if (!string.IsNullOrWhiteSpace(categoriaId))
            {
                query = query.Where(f => f.Category.Id == categoriaId);
            }
            // Ordenación
            switch (ordenar)
            {
                case "Nombre":
                    query = query.OrderBy(f => f.Name);
                    break;

                case "Precio":
                    query = query.OrderBy(f => f.Price);
                    break;
                case "views":
                    query = query.OrderByDescending(f => f.VisitsNumber);
                    break;
            }
            Funkos = query.ToList();
            Categorias = cResponse.Value;
            Proveedores = sresponse.Value;

            return Page();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(long funkoId)
        {
            if (User.Identity?.IsAuthenticated != true || !User.IsInRole("user"))
                return Forbid();

            var response = await _service.GetFunkoByIdAsync(funkoId);


            if (response.IsFailure)
            {
                TempData["Error"] = "No se ha encontrado el Funko.";
                return RedirectToPage();
            }

            if (response.Value is null)
            {
                TempData["Error"] = "El Funko devuelto es null.";
                return RedirectToPage();
            }

            var linea = _cartService.Add(response.Value);

            TempData["Exito"] = $"Se ha añadido {linea.Nombre} al carrito.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRestoreAsync(long id)
        {
            if (!User.IsInRole("admin"))
                return Forbid();

            var response = await _service.RestoreDeletedFunkoAsync(id);

            if (response.IsFailure)
            {
                TempData["Error"] = "No se ha podido restaurar el Funko.";
            }
            else
            {
                TempData["Exito"] = $"Se ha restaurado {response.Value.Name}.";
            }

            return RedirectToPage(new
            {
                estado,
                nombre,
                proveedorId,
                categoriaId,
                ordenar
            });
        }

    }
    
}
