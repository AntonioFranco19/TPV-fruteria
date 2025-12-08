namespace TPV;

public class Ticket
{
    public List<LineaVenta> LineaVenta { get; private set; }
    public DateTime Fecha { get; private set; }
    public double TotalGeneral { get; private set; }

    public Ticket(List<LineaVenta> lineasVenta, DateTime fecha)
    {
        LineaVenta = lineasVenta;
        Fecha = fecha;
    }

    public void AgregarProducto(LineaVenta item)
    {
        LineaVenta.Add(item);
    }

    public double CalcularTotal()
    {
        foreach (var item in LineaVenta)
        {
            TotalGeneral += item.Subtotal;
        }

        return TotalGeneral;
    }

    public void ImprimirTicket()
    {
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine($"| {"Producto", -40}| {"Cantidad", 10} | {"Precio", 15} |");
        foreach (var item in LineaVenta)
        {
            Console.WriteLine($"| {item.ToString()} |");
        }
        Console.WriteLine("---------------------------------------------------------");
        Console.WriteLine($"Total general:{CalcularTotal()}");
        
    }
}