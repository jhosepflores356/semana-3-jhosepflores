using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese cantidad de habitaciones: ");
        int habitaciones = int.Parse(Console.ReadLine());

        Console.Write("Ingrese cantidad de baños: ");
        int banos = int.Parse(Console.ReadLine());

        Console.Write("Ingrese cantidad de patios: ");
        int patios = int.Parse(Console.ReadLine());

        double total = (habitaciones * 30) + (banos * 10) + (patios * 15);

        Console.WriteLine("Total a pagar: S/. " + total);
    }
}