using Microsoft.AspNetCore.Http;
public class CartService(IHttpContextAccessor accessor) : ICartService
{
    /// <summary>Clave de la sesión donde vive la lista de líneas.</summary>
    private const string CartKey = "Carrito";

    /// <summary>
    /// La sesión de la petición en curso. Sin HttpContext no hay carrito: este servicio
    /// solo funciona dentro de una petición con el middleware de sesión configurado.
    /// </summary>
    private ISession Session => accessor.HttpContext?.Session
        ?? throw new InvalidOperationException(
            "No hay HttpContext disponible: el carrito solo existe dentro de una petición con sesión.");

    /// <inheritdoc />
    public IReadOnlyList<CartLine> GetLines() =>
        Session.GetJson<List<CartLine>>(CartKey) ?? [];

    /// <inheritdoc />
    public CartLine Add(FunkoDto funko)
    {
        var lineas = GetLines().ToList();
        var existente = lineas.FirstOrDefault(l => l.ProductoId == funko.Id);

        CartLine linea;
        if (existente is null)
        {
            linea = new CartLine(funko.Id, funko.Name, funko.Price, 1);
            lineas.Add(linea);
        }
        else
        {
            // Mismo producto: se sube la cantidad en lugar de repetir la línea.
            linea = existente with { Cantidad = existente.Cantidad + 1 };
            lineas[lineas.IndexOf(existente)] = linea;
        }

        Session.SetJson(CartKey, lineas);
        return linea;
    }

    /// <inheritdoc />
    public bool Remove(long productoId)
    {
        var lineas = GetLines().ToList();
        var quitada = lineas.RemoveAll(l => l.ProductoId == productoId) > 0;

        if (quitada)
        {
            Session.SetJson(CartKey, lineas);
        }

        return quitada;
    }

    /// <inheritdoc />
    public void Clear() => Session.Remove(CartKey);

    /// <inheritdoc />
    public int TotalUnits => GetLines().Sum(l => l.Cantidad);
}