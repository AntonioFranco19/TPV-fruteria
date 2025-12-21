namespace TPV;

public class Ticket
{
    public List<LineaVenta> LineaVenta { get; private set; }
    public DateTime Fecha { get; private set; }
    
    private decimal _totalGeneral;

    public Ticket(List<LineaVenta> lineasVenta, DateTime fecha)
    {
        LineaVenta = lineasVenta;
        Fecha = fecha.ToLocalTime();
    }

    public void AñadirLineaVenta(LineaVenta? item)
    {
        if (item != null)
        {
            LineaVenta.Add(item);
            return;
        }

        throw new Exception("No se ha podido añadir el producto al ticket.");
    }

    private decimal CalcularTotal()
    {
        foreach (var item in LineaVenta)
        {
            _totalGeneral += item.Subtotal;
        }

        return _totalGeneral;
    }

    public void ImprimirTicket()
    {
        if (_totalGeneral == 0)
        {
            CalcularTotal();
        }
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine($"Fecha: {Fecha}");
        Console.WriteLine($"| {"Producto", -40} | {"Tipo de unidad", 10} | {"Cantidad", 10} | {"Precio", 15} |");
        foreach (var item in LineaVenta)
        {
            Console.WriteLine($"| {item} |");
        }
        Console.WriteLine("---------------------------------------------------------");
        Console.WriteLine($"Total general:{_totalGeneral:C}");
        
    }

    public void CobrarTicket()
    {
        if (_totalGeneral == 0)
        {
            CalcularTotal();
        }
        
        Console.WriteLine($"El total del su compra es: {_totalGeneral:C}");
        Console.WriteLine("¡No tenemos tarjetero!, ¿Con qué billete va a pagar?");
        string? billete = Console.ReadLine();

        bool billeteValido = int.TryParse(billete, out int billeteInt);
        
        if (!billeteValido)
        {
            throw new Exception("Debe ingresar un caracter válido.");
        }

        if (billeteInt < _totalGeneral)
        {
            throw new Exception("¡No tienes suficiente dinero!");
        }
        
        Console.WriteLine("Genial! Aquí tiene su cambio:");
        CalcularCambio(billeteInt, _totalGeneral);
        
    }

    private void CalcularCambio(int billete,decimal total)
    {
        decimal deuda = billete - total;

        while(deuda != 0)
        {
            if (deuda >= 50)
            {
                deuda -= 50;
                Console.WriteLine("billete de 50€,");
            }

            if (deuda < 50 && deuda >= 20)
            {
                deuda -= 20;
                Console.WriteLine(" billete de 20€,");
            }

            if (deuda < 20 && deuda >= 10)
            {
                deuda -= 10;
                Console.WriteLine(" billete de 10€,");
            }

            if (deuda < 10 && deuda >= 5)
            {
                deuda -= 5;
                Console.WriteLine(" billete de 5€,");
            }

            if (deuda < 5)
            {
                Console.WriteLine($" {Math.Round(deuda, 2)}€ en monedas.");
                deuda = 0;
            }
        }
    }
}