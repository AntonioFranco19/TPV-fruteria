namespace TPV;

class Program
{
    
    public static void Main(string[] args)
    {
        int id = 1;
        
        List<Producto> productos = new List<Producto>();
        List<LineaVenta> lineasVenta = new List<LineaVenta>();

        Ticket ticket = new Ticket(lineasVenta, DateTime.Now);
        
        Producto platano = new Producto(id++, "Plátano", (decimal)1.95, TipoMedida.Kilo, 20);
        Producto manzana = new Producto(id++, "Manzana", (decimal)1.86, TipoMedida.Kilo, 18);
        Producto melocoton = new Producto(id++, "Melocoton", (decimal)2.35, TipoMedida.Kilo, 25);
        Producto pera = new Producto(id++, "Pera", (decimal)1.51, TipoMedida.Kilo, 15);
        Producto fresa = new Producto(id++, "Fresa", (decimal)1.95, TipoMedida.Kilo, 20);
        Producto mango = new Producto(id++, "Mango", (decimal)3.25, TipoMedida.Kilo, 10);
        Producto mandarina = new Producto(id++, "Mandarina", (decimal)1.03, TipoMedida.Kilo, 30);
        Producto cereza = new Producto(id++, "Cereza", (decimal)1.45, TipoMedida.Kilo, 23);
        Producto naranja = new Producto(id++,  "Naranja", (decimal)1.78, TipoMedida.Kilo, 30);
        Producto bolsa = new Producto(id,  "Bolsa", (decimal)0.10, TipoMedida.Unidad, 200);
        
        productos.Add(platano);
        productos.Add(manzana);
        productos.Add(melocoton);
        productos.Add(pera);
        productos.Add(fresa);
        productos.Add(mango);
        productos.Add(mandarina);
        productos.Add(cereza);
        productos.Add(naranja);
        productos.Add(bolsa);

        Console.WriteLine("Actividad realizada por:");
        Console.WriteLine("Jose Antonio Collado López");
        Console.WriteLine("Antonio Franco Cegarra");
        Console.WriteLine("============================================");
        Console.WriteLine("\n Bienvenido a la TPV de nuestra frutería.");
        
        string? input;

        do
        {
            Menu();
            input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    foreach (Producto producto in productos)
                    {
                        Console.WriteLine($"{producto} - Stock: {producto.Stock}");
                    }

                    break;
                case "2":
                    try
                    {
                        Console.WriteLine("\n¡Sólo estas navidades! Tenemos descuentos del 10% si compra más de 5 kg de un tipo de producto.");
                        Producto? productoBuscado = PreguntarProducto(productos);
                        if (productoBuscado != null)
                        {
                            decimal cantidad = PreguntarCantidad();
                            if (cantidad <= productoBuscado.Stock)
                            {
                                productoBuscado.ActualizarStock(cantidad);
                                LineaVenta nuevaLinea = new LineaVenta(productoBuscado, cantidad);
                                ticket.AñadirLineaVenta(nuevaLinea);
                                Console.WriteLine("\n Se ha añadido el producto correctamente.");
                            }
                            else
                            {
                                Console.WriteLine("¡No tenemos suficiente stock!");
                            }
                            
                        }
                        else
                        {
                            Console.WriteLine("No se ha encontrado el producto deseado.");
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }

                    break;
                
                case "3":
                    ticket.ImprimirTicket();
                    break;
                
                case "4":
                    try
                    {
                        ticket.CobrarTicket();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }

                    break;
                case "exit":
                    break;

                default:
                    Console.WriteLine("Opciones no validas");
                    break;
            }

            PausarPrograma();

        } while (!input!.Equals("exit"));
        
        Console.WriteLine("Gracias por utilizar nuestra TPV.");
        
    }

    public static void Menu()
    {
        Console.WriteLine("\n Se disponen las siguientes opciones, pulse el número para realizarlas.");
        Console.WriteLine("\n ====== M E N Ú ======");
        Console.WriteLine("1. Visualizar todos los productos de la tienda.");
        Console.WriteLine("2. Añadir producto al ticket.");
        Console.WriteLine("3. Imprimir el ticket actual.");
        Console.WriteLine("4. Pagar ticket.");
        Console.WriteLine("exit. Teclee exit para salir del programa.");
        Console.WriteLine("");
    }

    public static Producto? PreguntarProducto(List<Producto> productos)
    {
        // Pedir información al usuario para buscar por la lista productos y devolver el producto deseado.
        
        Console.WriteLine("¿Qué producto desea?");
        string? input = Console.ReadLine();
        
        if (input == null)
        {
            throw new Exception("Debe ingresar un valor");
        }
        
        input = input.ToLower();

        foreach (var producto in productos)
        {
            if (producto.Nombre.Equals(input))
            {
                return producto;
            }
        }

        return null;
    }

    public static decimal PreguntarCantidad()
    {
        // Pide la cantidad del producto que desea el cliente.
        
        Console.WriteLine("¿Cuánta cantidad desea? Recuerde: las frutas se piden en kilos y las bolsas en unidades.");
        Console.WriteLine("Si el número es decimal, debe ir separado por coma, si no, se añadirá una cantidad errónea." +
                          "");
        string? cantidad = Console.ReadLine();

        bool valido = decimal.TryParse(cantidad, out decimal cantidadDec);
        
        if (!valido)
        {
            throw new Exception("Caracteres inválidos.");
        }

        return cantidadDec;
    }

    public static void PausarPrograma()
    {
        Console.WriteLine("Pulsa cualquier tecla para continuar.");
        Console.ReadKey();
        Console.Clear();
    }

}

