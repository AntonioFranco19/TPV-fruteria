namespace TPV;

public class Producto
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public double PrecioUnitario { get; private set; }
    public TipoMedida TipoMedida { get; private set; }
    
    

    public Producto(int id, string nombre, double precioUnitario, TipoMedida tipoMedida)
    {
        Id = id;
        Nombre = nombre;
        PrecioUnitario = precioUnitario;
        TipoMedida = tipoMedida;
    }

    public override string ToString()
    {
        return $"{Id} - {Nombre} ({PrecioUnitario:c}/{TipoMedida} IVA no incluido)";
    }
}