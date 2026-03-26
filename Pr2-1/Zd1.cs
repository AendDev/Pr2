using System;

class Zd1
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        double result;

        if (x > 3)
        {
            result = -3 * x + 9;
        }
        else
        {
            result = Math.Pow(x, 3) / (Math.Pow(x, 2) + 8);
        }

        Console.WriteLine($"f({x}) = {result}");
        Console.WriteLine($"f({x}) = {result:F4}");
    }
}
