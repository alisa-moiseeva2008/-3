using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 14. Проверка последней цифры числа");     
        Console.Write("Введите натуральное число: ");
        int n = int.Parse(Console.ReadLine());       
        int lastDigit = n % 10;     
        Console.WriteLine($"\nЧисло: {n}, последняя цифра: {lastDigit}");
        bool isEven = lastDigit % 2 == 0;
        Console.WriteLine($"а) Число заканчивается четной цифрой: {isEven}");
        bool isOdd = lastDigit % 2 != 0;
        Console.WriteLine($"б) Число заканчивается нечетной цифрой: {isOdd}");    
        Console.ReadKey();
    }
}