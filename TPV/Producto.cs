namespace TPV;

public class Producto
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public TipoMedida TipoMedida { get; private set; }
    public decimal Stock { get; private set; }

    private protected double Iva = 1.21;

    public Producto(int id, string nombre, decimal precioUnitario, TipoMedida tipoMedida, decimal stock)
    {
        Id = id;
        Nombre = nombre.ToLower();
        PrecioUnitario = precioUnitario;
        TipoMedida = tipoMedida;
        Stock = stock;
    }

    public override string ToString()
    {
        return $"{Id} - {Nombre} ({PrecioUnitario*(decimal)Iva:c}/{TipoMedida}) stock: {Stock}";
    }

    public void ActualizarStock(decimal cantidad)
    {
        Stock -= cantidad;
    }
}