using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 13. Сравнение скоростей");   
        Console.Write("Введите скорость в км/ч: ");
        double kmh = double.Parse(Console.ReadLine());   
        Console.Write("Введите скорость в м/с: ");
        double ms = double.Parse(Console.ReadLine());
        double msInKmh = ms * 3.6;
        Console.WriteLine($"\n{kmh} км/ч и {ms} м/с ({msInKmh} км/ч)"); 
        if (kmh > msInKmh)
            Console.WriteLine("Скорость в км/ч больше");
        else if (msInKmh > kmh)
            Console.WriteLine("Скорость в м/с больше");
        else
            Console.WriteLine("Скорости равны");  
        Console.ReadKey();
    }
}