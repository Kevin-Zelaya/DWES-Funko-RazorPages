using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoPages.Pages.funkos
{
    public class CatalogoModel(
        IFunkoService _service,
        ICategoryService _categoryService,
        ISupplierService _supplierService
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
        public IReadOnlyList<FunkoDto> Funkos {get; private set;} = [];
        public IReadOnlyList<CategoryDto> Categorias {get; private set;} = [];
        public IReadOnlyList<SupplierDto> Proveedores {get; private set;} = [];
        public async Task OnGetAsync()
        {
            var response = _service.GetAllFunkos();
            var sresponse = _supplierService.GetAllSuppliersAsync(); // de forma concurrente ;)
            await Task.WhenAll(response, sresponse);
            var cResponse = await _categoryService.GetAllCategoriesAsync();

            // Filtros
            var query = response.Result.Value.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var cnombre = nombre.Trim().ToLower();
                query = query.Where(f =>
                    f.Name.Trim().ToLower().Contains(cnombre));
            }
            if (!string.IsNullOrWhiteSpace(proveedorId))
            {
                query = query.Where(f => f.Supplier.Id == proveedorId);
            }
            if (!string.IsNullOrWhiteSpace(categoriaId))
            {
                query = query.Where(f => f.Category.Id == categoriaId);
            }
            Console.WriteLine(ordenar+"--------------------");

            // Ordenación
            switch (ordenar)
            {
                case "Nombre":
                    query = query.OrderBy(f => f.Name);
                    break;
                case "Precio":
                    query = query.OrderBy(f => f.Price);
                    break;
                default:
                    break;
            }
                    

            Funkos = query.ToList();
            Categorias = cResponse.Value;
            Proveedores = sresponse.Result.Value;
        }

    }
    
}
