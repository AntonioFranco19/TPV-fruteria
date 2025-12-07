namespace TPV;

public class Ticket
{
    public List<LineaVenta> LineaVenta { get; private set; }
    public DateTime Fecha { get; private set; }
    public double TotalGeneral { get; private set; }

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
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"| {"Producto", -15}| {"Cantidad", 0} | {"Precio", 10} |");
        foreach (var item in LineaVenta)
        {
            item.ToString();
        }
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Total general:{TotalGeneral}");
        
    }
}