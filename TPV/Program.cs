using System.Security.Cryptography;

namespace TPV;

class AñadirLineaVenta
{
    
    public static void Main(string[] args)
    {
        int id = 1;
        const double IVA = 0.21;
        
        List<Producto> productos = new List<Producto>();
        List<LineaVenta> lineasVenta = new List<LineaVenta>();
        
        Producto platano = new Producto(id++, "Plátano", 1.95, TipoMedida.Kilo);
        Producto manzanas = new Producto(id++, "Manzanas", 1.86, TipoMedida.Kilo);
        Producto melocoton = new Producto(id++, "Melocoton", 2.35, TipoMedida.Kilo);
        Producto pera = new Producto(id++, "Pera", 3.01, TipoMedida.Kilo);
        Producto fresa = new Producto(id++, "Fresa", 1.95, TipoMedida.Kilo);
        Producto mango = new Producto(id++, "Mango", 3.25, TipoMedida.Kilo);
        Producto aceiteDeOliva = new Producto(id++, "Aceite de oliva virgen extra", 6.95, TipoMedida.Litro);
        Producto cereza = new Producto(id++, "Cereza", 1.45, TipoMedida.Kilo);
        Producto naranja = new Producto(id++,  "Naranja", 1.78, TipoMedida.Kilo);
        Producto bolsa = new Producto(id++,  "Bolsa", 0.10, TipoMedida.Unidad);
        
        productos.Add(platano);
        productos.Add(manzanas);
        productos.Add(melocoton);
        productos.Add(pera);
        productos.Add(fresa);
        productos.Add(mango);
        productos.Add(aceiteDeOliva);
        productos.Add(cereza);
        productos.Add(naranja);
        productos.Add(bolsa);

        Console.WriteLine("Actividad realizada por:");
        Console.WriteLine("Jose Antonio Collado López");
        Console.WriteLine("Antonio Franco Cegarra");
        Console.WriteLine("============================================");
        Console.WriteLine("Bienvenido a la TPV de nuestra frutería.");
        Console.WriteLine("Se disponen las siguientes opciones, pulse el número para realizarlas.");
        Console.WriteLine("1. Visualizar todos los productos de la tienda.");
        Console.WriteLine("2. Añadir producto al ticket.");
        Console.WriteLine("3. Imprimir el ticket actual.");
        Console.WriteLine("exit. Teclee exit para salir del programa.");
        
        string input = Console.ReadLine();
        
        while (!input.Equals("exit"))
        {
           switch (input)
                   {
                      case "1":
                          foreach (Producto producto in productos)
                          {
                              Console.WriteLine(producto.ToString());
                          }
                          break;
                      case "2":
                          AñadirLineaVenta();
                          break;
                      case "3":
                          MostrarTicket();
                          break;
                          
                      default:
                          Console.WriteLine("Opciones no validas");
                          break;
                   } 
           input = Console.ReadLine();
        }
        Console.WriteLine("Gracias por utilizar nuestra TPV.");
        
        void AñadirLineaVenta()
        {
            Console.WriteLine("Por favor inserte el nombre del producto:");
            string? nombreProducto = Console.ReadLine();
        
            Console.WriteLine("Qué cantidad desea? nuestras frutas se compran en kilos, disponemos de bolsas que se compran por unidades.");
            string? cantidad =  Console.ReadLine();

            try
            {
                for (int i = 0; i < productos.Count; i++)
                {
                    if (productos[i].Nombre == nombreProducto && double.TryParse(cantidad, out double cantidadProducto))
                    {
                        Producto productoVendido = new Producto(productos[i].Id, productos[i].Nombre,
                            productos[i].PrecioUnitario, productos[i].TipoMedida);
                        LineaVenta lineaVenta = new LineaVenta(productoVendido, cantidadProducto);
                        lineasVenta.Add(lineaVenta);
                        Console.WriteLine("producto añadido exitosamente.");
                        lineaVenta.ToString();
                        break;
                    }
                }
                Console.WriteLine("No se encontro el producto");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Se ha producido un error: {e.Message}");
            }

            
        }

        void MostrarTicket()
        {
            DateTime fecha = DateTime.Now;
            Ticket Ticket = new Ticket(lineasVenta, fecha);
            Ticket.ImprimirTicket();
        }
    }
    
}