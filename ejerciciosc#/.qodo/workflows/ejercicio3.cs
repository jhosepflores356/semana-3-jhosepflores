using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese temperatura en Celsius: ");
        double c = double.Parse(Console.ReadLine());

        double f = c * (9.0 / 5) + 32;
        double k = c + 273.15;

        Console.WriteLine("Fahrenheit: " + f);
        Console.WriteLine("Kelvin: " + k);
    }
}