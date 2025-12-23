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
            if (item.Cantidad >= 5)
            {
                Console.WriteLine($"Se ha aplicado un descuento del 10% en {item.Producto.Nombre}.");
                item.AplicarDescuento();
            }
            LineaVenta.Add(item);
            return;
        }

        throw new Exception("No se ha podido añadir el producto al ticket.");
    }

    private void CalcularTotal()
    {
        if (_totalGeneral > 0)
        {
            _totalGeneral = 0;
        }
        
        foreach (var item in LineaVenta)
        {
            _totalGeneral += item.Subtotal;
        }
        
    }

    public void ImprimirTicket()
    {
        
        CalcularTotal();
        
        Console.WriteLine("--------------------------------------------------------------------------------------------------");
        Console.WriteLine($"Fecha: {Fecha}");
        Console.WriteLine("--------------------------------------------------------------------------------------------------");

        Console.WriteLine($"| {"Producto", -40} | {"Tipo de unidad", 15} | {"Cantidad", 15} | {"Precio", 15} |");
        foreach (var item in LineaVenta)
        {
            Console.WriteLine($"| {item} |");
        }
        Console.WriteLine("--------------------------------------------------------------------------------------------------");
        Console.WriteLine($"Total general:{_totalGeneral:C}");
        Console.WriteLine("--------------------------------------------------------------------------------------------------");

        
    }

    public void CobrarTicket()
    {
        
        CalcularTotal();
        
        Console.WriteLine($"El total del su compra es: {_totalGeneral:C}");
        decimal dinero = PreguntarDinero();
        
        Console.WriteLine("Genial! Aquí tiene su cambio:");
        CalcularCambio(dinero, _totalGeneral);
        
        Console.WriteLine("¡Que tenga un buen día!");
        LimpiarTicket();
        
    }

    private void CalcularCambio(decimal dinero, decimal total)
    {
        decimal deuda = dinero - total;

        while(deuda > 0)
        {
            if (deuda >= 50)
            {
                deuda -= 50;
                Console.WriteLine(" billete de 50€,");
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

            if (deuda < 5 && deuda >= 2 )
            {
                deuda -= 2;
                Console.WriteLine($" moneda de 2€, ");
            }
            if (deuda < 2 && deuda >= 1)
            {
                deuda -= 1;
                Console.WriteLine(" mondea de 1€, ");
            }

            if (deuda < 1)
            {
                int cents = (int)(Math.Round(deuda, 2) * 100);
                while (cents > 0)
                {

                    if (cents >= 50)
                    {
                        cents -= 50;
                        Console.WriteLine(" moneda de 50 cents, ");
                    }

                    if (cents < 50 && cents >= 20)
                    {
                        cents -= 20;
                        Console.WriteLine(" moneda de 20 cents, ");
                    }

                    if (cents < 20 && cents >= 10)
                    {
                        cents -= 10;
                        Console.WriteLine(" moneda de 10 cents, ");
                    }

                    if (cents < 10 && cents >= 5)
                    {
                        cents -= 5;
                        Console.WriteLine(" moneda de 5 cents, ");
                    }

                    if (cents < 5 && cents >= 2)
                    {
                        cents -= 2;
                        Console.WriteLine(" moneda de 2 cents, ");
                    }

                    if (cents < 2 && cents >= 1)
                    {
                        cents -= 1;
                        Console.WriteLine(" moneda de 1 cents, ");
                    }

                    if (cents == 0)
                    {
                        deuda = 0;
                        break;
                    }
                }
            }
        }
    }

    public decimal PreguntarDinero()
    {
        Console.WriteLine("¡No tenemos tarjetero!, ¿Cuánto dinero me da para pagar?");
        string? dinero = Console.ReadLine();

        bool dineroValido = decimal.TryParse(dinero, out decimal dineroDec);
        
        if (!dineroValido)
        {
            throw new Exception("Debe ingresar un caracter válido.");
        }

        if (dineroDec < _totalGeneral)
        {
            throw new Exception("¡No tienes suficiente dinero!");
        }

        return dineroDec;
    }

    public void LimpiarTicket()
    {
        foreach (var linea in LineaVenta.ToList())
        {
            LineaVenta.Remove(linea);
        }
    }
}