using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите номер месяца (1-12): ");
        int month = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите число месяца: ");
        int day = Convert.ToInt32(Console.ReadLine());

        if (month < 1 || month > 12)
        {
            Console.WriteLine("Ошибка: номер месяца должен быть от 1 до 12");
            return;
        }

        if (day < 1 || day > 31)
        {
            Console.WriteLine("Ошибка: число должно быть от 1 до 31");
            return;
        }

        int dayOfYear = 0;

        switch (month)
        {
            case 1:
                if (day > 31)
                {
                    Console.WriteLine("Ошибка: в январе не может быть больше 31 дня");
                    return;
                }
                dayOfYear = day;
                break;

            case 2:
                if (day > 28)
                {
                    Console.WriteLine("Ошибка: в феврале невисокосного года не может быть больше 28 дней");
                    return;
                }
                dayOfYear = 31 + day;
                break;

            case 3:
                if (day > 31)
                {
                    Console.WriteLine("Ошибка: в марте не может быть больше 31 дня");
                    return;
                }
                dayOfYear = 31 + 28 + day;
                break;

            case 4:
                if (day > 30)
                {
                    Console.WriteLine("Ошибка: в апреле не может быть больше 30 дней");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + day;
                break;

            case 5:
                if (day > 31)
                {
                    Console.WriteLine("Ошибка: в мае не может быть больше 31 дня");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + 30 + day;
                break;

            case 6:
                if (day > 30)
                {
                    Console.WriteLine("Ошибка: в июне не может быть больше 30 дней");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + 30 + 31 + day;
                break;

            case 7:
                if (day > 31)
                {
                    Console.WriteLine("Ошибка: в июле не может быть больше 31 дня");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + 30 + 31 + 30 + day;
                break;

            case 8:
                if (day > 31)
                {
                    Console.WriteLine("Ошибка: в августе не может быть больше 31 дня");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + 30 + 31 + 30 + 31 + day;
                break;

            case 9:
                if (day > 30)
                {
                    Console.WriteLine("Ошибка: в сентябре не может быть больше 30 дней");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + 30 + 31 + 30 + 31 + 31 + day;
                break;

            case 10:
                if (day > 31)
                {
                    Console.WriteLine("Ошибка: в октябре не может быть больше 31 дня");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + 30 + 31 + 30 + 31 + 31 + 30 + day;
                break;

            case 11:
                if (day > 30)
                {
                    Console.WriteLine("Ошибка: в ноябре не может быть больше 30 дней");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + 30 + 31 + 30 + 31 + 31 + 30 + 31 + day;
                break;

            case 12:
                if (day > 31)
                {
                    Console.WriteLine("Ошибка: в декабре не может быть больше 31 дня");
                    return;
                }
                dayOfYear = 31 + 28 + 31 + 30 + 31 + 30 + 31 + 31 + 30 + 31 + 30 + day;
                break;
        }

        Console.WriteLine($"{day}.{month} является {dayOfYear}-м днем в невисокосном году");
    }
}
