namespace TPV;

public class LineaVenta
{
    public Producto Producto { get; private set; }
    public double Cantidad { get; private set; }
    public double Subtotal { get; private set; }
    public const double IVA = 1.21;

    public LineaVenta(Producto producto, double cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
        Subtotal = (Producto.PrecioUnitario * Cantidad) * IVA;
    }

    public override string ToString()
    {
        return $"{Producto, -15} | {Cantidad, 0} | {Subtotal, 10}";
    }
}

