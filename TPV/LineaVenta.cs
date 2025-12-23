namespace TPV;

public class LineaVenta
{
    public Producto Producto { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal Subtotal { get; private set; }
    public const double Iva = 1.21;

    public LineaVenta(Producto producto, decimal cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
        Subtotal = Producto.PrecioUnitario * Cantidad * (decimal)Iva;
    }

    public override string ToString()
    {
        return $"{Producto, -40} | {Producto.TipoMedida, 15} | {Cantidad, 15} | {Subtotal, 15}";
    }

    public void AplicarDescuento()
    {
        Subtotal *= (decimal)0.9;
    }
}

