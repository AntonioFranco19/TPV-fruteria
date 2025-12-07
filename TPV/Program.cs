using System.Security.Cryptography;

namespace TPV;

class TPV
{
    public static void Main(string[] args)
    {
        int id = 1;
        const double IVA = 0.21;
        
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
        
        List<string> productos = new List<string>();
        productos.Add(platano.ToString());
        productos.Add(manzanas.ToString());
        productos.Add(melocoton.ToString());
        productos.Add(pera.ToString());
        productos.Add(fresa.ToString());
        productos.Add(mango.ToString());
        productos.Add(aceiteDeOliva.ToString());
        productos.Add(cereza.ToString());
        productos.Add(naranja.ToString());
        productos.Add(bolsa.ToString());

        foreach (string producto in productos)
        {
            Console.WriteLine(producto);
        }
    }
}