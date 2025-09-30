using ConsoleApp6.Interfaces;
using ConsoleApp6.Interfaces.Ejercicio3._0;
using ConsoleApp6.Models;
using ConsoleApp6.Models.Ejercicio6;

public class Program
{
    public static void Main(string[] args)
    {

        //ejercicio 1
        var pat = new Pato();
        pat.Volar();
        pat.Correr();
        Console.WriteLine("--Final ejercicio 1--\n");

        //ejercicio 2
        var mot = new Moto();
        mot.electrico();
        mot.Vehiculo();
        mot.Ruedas();
        mot.Colorar();
        
        var tes = new Tesla();
        tes.Vehiculo();
        tes.electrico();
        Console.WriteLine("--Final ejercicio 2--\n");

        //ejercicio 3
        var notificaciones = new List<INotificacion>()
        {
            new NotificacionEmail(),
            new NotificacionSms()
        };

        foreach (var notification in notificaciones)
        {
            notification.enviarMensaje("hola");
        }
        Console.WriteLine("--Final ejercicio 3--\n");

        //ejercicio 4
        var pagos = new List<IPago>()
        {
            new PagoEfectivo(),
            new PagoTarjeta()
        };

        foreach (var pago in pagos)
        {
            pago.Pago();
        }
        Console.WriteLine("--Final ejercicio 4--\n");
    
        //ejercicio 5
        
        var repo = new RepositorioUsuario();
        
        Console.WriteLine("=== Usuarios ===");
        
        repo.agregar(new Usuario{Nombre = "Sarah"});
        repo.agregar(new Usuario{Nombre = "Camila"});
        repo.agregar(new Usuario{Nombre = "Anamaria"});

        foreach (var rec in repo.obtener())
        {
            Console.WriteLine($"Usuarios en repo: {rec.Nombre}");
        }
        Console.WriteLine("--Final ejercicio 5--\n");
        
        //ejercicio 6

        var repoP = new RepositorioProdructo();
        
        Console.WriteLine("=== Productos ===");

        repoP.Crear(new Producto { Nombre = "galletas" , Precio = 20 });
        repoP.Crear(new Producto { Nombre = "Termo" , Precio = 100 });

        foreach (var rep in repoP.Listar())
        {
            Console.WriteLine($"El producto es: {rep.Nombre} y su precio: {rep.Precio}");
        }
        Console.WriteLine("--Final ejercicio 6--\n");
    }
}




