using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoPages.Pages.funkos
{
    public class CarritoModel(ICartService carrito, IFunkoService servicio) : PageModel
    {
        
        /// <summary>Líneas que hay ahora en la sesión.</summary>
        public IReadOnlyList<CartLine> Lineas { get; private set; } = [];

        /// <summary>
        /// Pinta el carrito con las líneas de la sesión.
        /// </summary>
        public void OnGet() => Lineas = carrito.GetLines();

        /// <summary>
        /// Añade una unidad del producto. En el formulario solo viaja el identificador:
        /// el precio lo manda el servidor, que es quien lo lee del catálogo.
        /// El nombre del handler es el valor de asp-page-handler en la vista.
        /// </summary>
        /// <param name="id">Identificador del producto que se añade.</param>
        /// <returns>Redirect al carrito con el aviso en TempData.</returns>
        public async Task<IActionResult> OnPostAnadirAsync(long id)
        {
            var funko = await servicio.GetFunkoByIdAsync(id);
            if (funko.IsFailure)
            {
                TempData["Error"] = funko.Error;
                return RedirectToPage("/funkos/catalogo");
            }

            var linea = carrito.Add(funko.Value);
            TempData["Exito"] = $"\"{linea.Nombre}\" se ha añadido al carrito";
            return RedirectToPage();
        }

        /// <summary>
        /// Quita la línea entera del producto indicado.
        /// </summary>
        /// <param name="id">Identificador del producto que se quita.</param>
        /// <returns>Redirect al carrito con el aviso en TempData.</returns>
        public IActionResult OnPostQuitar(long id)
        {
            Console.WriteLine($"ID recibido: {id}");

            var quitada = carrito.Remove(id);

            Console.WriteLine($"¿Se ha eliminado?: {quitada}");

            TempData[quitada ? "Exito" : "Error"] = quitada
                ? "Producto retirado del carrito"
                : "Ese producto ya no estaba en el carrito";

            return RedirectToPage();
        }

        /// <summary>
        /// Vacía el carrito entero: borra la clave de la sesión.
        /// </summary>
        /// <returns>Redirect al carrito con el aviso en TempData.</returns>
        public IActionResult OnPostVaciarAsync()
        {
            carrito.Clear();
            TempData["Exito"] = "Carrito vaciado";
            return RedirectToPage();
        }
    }
}
