using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 22. Работа светофора для пешеходов");
        Console.WriteLine("Цикл: 3 мин зеленый, 2 мин красный");
        Console.Write("Введите время в минутах от начала часа (t): ");
        double t = double.Parse(Console.ReadLine());
        double position = t % 5;
        Console.Write($"\nВремя {t} мин: ");
        if (position < 3)
            Console.WriteLine("горит ЗЕЛЕНЫЙ сигнал");
        else
            Console.WriteLine("горит КРАСНЫЙ сигнал");
        Console.ReadKey();
    }
}