using ConsoleApp6.Interfaces;

namespace ConsoleApp6.Models;



public class Tesla : IVehiculo, IElectrico
{
    public void Vehiculo()
    {
        Console.WriteLine("\n=== Tesla ===");
        Console.WriteLine("el carro Tesla es un vehiculo");
    }

    public void electrico()
    {
        Console.WriteLine("el carro Tesla es electrico");
    }
}