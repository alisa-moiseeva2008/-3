using System;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 7. Вычисление y = sin(x) при x>0, иначе y = cos(x)");     
        Console.Write("Введите x: ");
        double x = double.Parse(Console.ReadLine());
        double y;
        if (x > 0)
        {
            y = Math.Sin(x);
            Console.WriteLine($"x > 0, используем sin({x})");
        }
        else
        {
            y = Math.Cos(x);
            Console.WriteLine($"x <= 0, используем cos({x})");
        }  
        Console.WriteLine($"y = {y}");
        
        Console.ReadKey();
    }
}