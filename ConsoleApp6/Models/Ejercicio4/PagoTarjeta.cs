using ConsoleApp6.Interfaces;

namespace ConsoleApp6.Models;

public class PagoTarjeta : IPago
{
    public void Pago()
    {
        Console.WriteLine("el pago es en tarjeta");
    }
}