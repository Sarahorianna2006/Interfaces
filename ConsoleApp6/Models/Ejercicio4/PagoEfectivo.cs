using ConsoleApp6.Interfaces;

namespace ConsoleApp6.Models;

public class PagoEfectivo : IPago
{
    public void Pago()
    {
        Console.WriteLine("=== Pago ===");
        Console.WriteLine("el pago es en efectivo");
    }
}