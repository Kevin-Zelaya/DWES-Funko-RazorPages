using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DetailsModel(
    IFunkoService _service,
    ICartService _cartService) : PageModel
{
    public FunkoDto Funko { get; private set; } = null!;

    private async Task<bool> CargarFunkoAsync(
        long id,
        CancellationToken ct)
    {
        var response = await _service.GetFunkoByIdAsync(id, ct);

        if (response.IsFailure)
            return false;
        // Contador 
        var contador = await _service.GetVisitasAsync(id, ct);
        if (contador.IsFailure)
            return false;
        Funko = response.Value with {VisitsNumber = contador.Value};
        return true;
    }

    // Se ejecuta al entrar en la página de detalles.
    public async Task<IActionResult> OnGetAsync(
        long id,
        CancellationToken ct)
    {
        if (!await CargarFunkoAsync(id, ct))
            return NotFound();

        // Solo contamos visitas al consultar los detalles.
        await _service.IncrementarVisitasAsync(id, ct);

        return Page();
    }

    // Se ejecuta al añadir el Funko al carrito.
    public async Task<IActionResult> OnPostAddToCartAsync(
        long funkoId,
        CancellationToken ct)
    {
        if (User.Identity?.IsAuthenticated != true ||
            !User.IsInRole("user"))
        {
            return Forbid();
        }

        if (!await CargarFunkoAsync(funkoId, ct))
        {
            TempData["Error"] = "No se ha encontrado el Funko.";
            return RedirectToPage("./Catalogo");
        }

        var linea = _cartService.Add(Funko);

        TempData["Exito"] =
            $"Se ha añadido {linea.Nombre} al carrito.";

        // Redirigimos al catálogo para no ejecutar de nuevo OnGetAsync.
        return RedirectToPage("./Catalogo");
    }
}