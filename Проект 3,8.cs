using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 8. Сравнение двух чисел");
        Console.Write("Введите первое число: ");
        double a = double.Parse(Console.ReadLine()); 
        Console.Write("Введите второе число: ");
        double b = double.Parse(Console.ReadLine());
        Console.WriteLine($"\nЧисла: {a} и {b}");
        if (a > b)
            Console.WriteLine($"а) Больше: {a}");
        else if (b > a)
            Console.WriteLine($"а) Больше: {b}");
        else
            Console.WriteLine("а) Числа равны");
        if (a < b)
            Console.WriteLine($"б) Меньше: {a}");
        else if (b < a)
            Console.WriteLine($"б) Меньше: {b}");
        else
            Console.WriteLine("б) Числа равны");
        Console.ReadKey();
    }
}