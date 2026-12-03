public interface ICartService
{
    /// <summary>
    /// Líneas que hay ahora en el carrito; vacío si es la primera visita.
    /// </summary>
    /// <returns>Las líneas del carrito.</returns>
    IReadOnlyList<CartLine> GetLines();

    /// <summary>
    /// Añade una unidad del producto; si ya estaba, sube la cantidad en vez de repetir la línea.
    /// </summary>
    /// <param name="producto">Producto que se añade, con su precio del momento.</param>
    /// <returns>La línea resultante, con la cantidad actualizada.</returns>
    CartLine Add(FunkoDto producto);

    /// <summary>
    /// Quita la línea entera del producto indicado.
    /// </summary>
    /// <param name="productoId">Identificador del producto.</param>
    /// <returns>true si había una línea; false si no estaba en el carrito.</returns>
    bool Remove(long productoId);

    /// <summary>
    /// Vacía el carrito entero.
    /// </summary>
    void Clear();

    /// <summary>
    /// Suma de unidades de todas las líneas, para el contador del layout.
    /// </summary>
    int TotalUnits { get; }
}