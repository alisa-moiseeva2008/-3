using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 18. Определение високосного года"); 
        Console.Write("Введите год: ");
        int year = int.Parse(Console.ReadLine()); 
        bool isLeap;   
        if (year % 400 == 0)
            isLeap = true;
        else if (year % 100 == 0)
            isLeap = false;
        else if (year % 4 == 0)
            isLeap = true;
        else
            isLeap = false;
        Console.WriteLine($"\nГод {year} {(isLeap ? "високосный" : "не високосный")}");   
        Console.ReadKey();
    }
}