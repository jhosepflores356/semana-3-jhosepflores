using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese consumo en kWh: ");
        double kwh = double.Parse(Console.ReadLine());

        double subtotal = 5.00 + (kwh * 0.55);
        double igv = subtotal * 0.18;
        double total = subtotal + igv;

        Console.WriteLine("Subtotal: S/. " + subtotal);
        Console.WriteLine("IGV: S/. " + igv);
        Console.WriteLine("Total a pagar: S/. " + total);
    }
}