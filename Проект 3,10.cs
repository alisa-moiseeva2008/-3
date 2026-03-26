using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 10. Максимум и минимум из трех чисел");
        Console.WriteLine("(без использования полного условного оператора)");       
        Console.Write("Введите первое число: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Введите второе число: ");
        double b = double.Parse(Console.ReadLine());       
        Console.Write("Введите третье число: ");
        double c = double.Parse(Console.ReadLine());
        double max = a;
        if (b > max) max = b;
        if (c > max) max = c;
        double min = a;
        if (b < min) min = b;
        if (c < min) min = c;    
        Console.WriteLine($"\nЧисла: {a}, {b}, {c}");
        Console.WriteLine($"Наибольшее: {max}");
        Console.WriteLine($"Наименьшее: {min}"); 
        Console.ReadKey();
    }
}