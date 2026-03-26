using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        int x = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите значение y: ");
        int y = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Исходные значения: x = {x}, y = {y}");

        if (x < y)
        {
            int temp = x;
            x = y;
            y = temp;
        }

        Console.WriteLine($"После перераспределения: x = {x}, y = {y}");
        Console.WriteLine($"В x оказалось большее значение: {x}");
        Console.WriteLine($"В y оказалось меньшее значение: {y}");
    }
}
