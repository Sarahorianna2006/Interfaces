using ConsoleApp6.Interfaces;
using ConsoleApp6.Interfaces.Ejercicio3._0;

namespace ConsoleApp6.Models;

public class NotificacionEmail : INotificacion
{
    public void enviarMensaje(string mensaje)
    {
        Console.WriteLine("=== Mensajes ===");
        Console.WriteLine($"enviando email: {mensaje}");
    }
}

