using ConsoleApp6.Interfaces;

namespace ConsoleApp6.Models;

public class Pato : IVolar, ICorrer
{
    public void Volar()
    {
        Console.WriteLine("=== Pato ===");
        Console.WriteLine("el pato esta volando");
    }

    public void Correr()
    {
        Console.WriteLine("el pato esta correriendo");
    }
}