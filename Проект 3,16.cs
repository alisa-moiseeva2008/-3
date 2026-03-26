using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 16. Проверка, является ли число делителем"); 
        Console.Write("Введите число a: ");
        int a = int.Parse(Console.ReadLine());    
        Console.Write("Введите число b: ");
        int b = int.Parse(Console.ReadLine()); 
        Console.WriteLine($"\na = {a}, b = {b}");
        if (a != 0 && b % a == 0)
            Console.WriteLine($"а) {a} является делителем {b}");
        else
            Console.WriteLine($"а) {a} НЕ является делителем {b}");
        if (b != 0 && a % b == 0)
            Console.WriteLine($"б) {b} является делителем {a}");
        else
            Console.WriteLine($"б) {b} НЕ является делителем {a}");
        Console.ReadKey();
    }
}