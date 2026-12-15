public record CartLine(long ProductoId, string Nombre, double Precio, int Cantidad)
{
    /// <summary>Importe de la línea: precio por cantidad.</summary>
    public double Subtotal => Precio * Cantidad;
}