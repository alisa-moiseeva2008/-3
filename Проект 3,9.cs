using System;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 9. Максимум и минимум из двух чисел");    
        Console.Write("Введите первое число: ");
        double a = double.Parse(Console.ReadLine()); 
        Console.Write("Введите второе число: ");
        double b = double.Parse(Console.ReadLine());   
        double max = a > b ? a : b;
        double min = a < b ? a : b; 
        Console.WriteLine($"\nЧисла: {a} и {b}");
        Console.WriteLine($"Максимальное: {max}");
        Console.WriteLine($"Минимальное: {min}"); 
        Console.ReadKey();
    }
}