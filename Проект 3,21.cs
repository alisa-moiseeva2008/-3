using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 21. Максимум и минимум из двух чисел");
        Console.WriteLine("(без использования полного условного оператора)");   
        Console.Write("Введите первое число: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Введите второе число: ");
        double b = double.Parse(Console.ReadLine());    
        Console.WriteLine($"\nЧисла: {a} и {b}");
        double max1 = a;
        if (b > max1) max1 = b;
        double min1 = a;
        if (b < min1) min1 = b; 
        Console.WriteLine($"а) Два неполных оператора: max = {max1}, min = {min1}");
        double max2 = a > b ? a : b;
        double min2 = a < b ? a : b;
        Console.WriteLine($"б) Один неполный оператор: max = {max2}, min = {min2}");
        Console.ReadKey();
    }
}