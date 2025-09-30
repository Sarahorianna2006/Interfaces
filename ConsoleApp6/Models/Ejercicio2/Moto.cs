using ConsoleApp6.Interfaces;

namespace ConsoleApp6.Models;

public interface IRuedas;


public class Moto : IVehiculo, IElectrico, IRuedas, IColor
{
    public void electrico()
    {
        Console.WriteLine("=== Moto ===");
        Console.WriteLine("La moto es electrica");
    }
    public void Vehiculo()
    {
        Console.WriteLine("La moto es un vehiculo");
    }

    public void Ruedas()
    {
        Console.WriteLine("La moto tiene 2 ruedas");
    }


    public void Colorar()
    {
        Console.WriteLine("La moto tiene un color");
    }
}