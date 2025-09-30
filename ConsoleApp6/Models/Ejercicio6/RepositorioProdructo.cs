using ConsoleApp6.Interfaces.Ejercicio6._0;

namespace ConsoleApp6.Models.Ejercicio6;

public class RepositorioProdructo : IProducto<Producto>
{
    private List<Producto> productos = new List<Producto>();
    
    public void Crear(Producto entidad)
    {
        productos.Add(entidad);
        Console.WriteLine("Producto Creado");
    }

    public IEnumerable<Producto> Listar()
    {
        return productos;
    }
    
}