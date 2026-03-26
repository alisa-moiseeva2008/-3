using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 27. Определение месяца");
        Console.WriteLine("С начала 1990 года прошло n месяцев и 2 дня");
        
        Console.Write("Введите количество месяцев n: ");
        int n = int.Parse(Console.ReadLine());
        int monthNumber = (n % 12) + 1; 
        string[] months = {
            "январь", "февраль", "март", "апрель", "май", "июнь",
            "июль", "август", "сентябрь", "октябрь", "ноябрь", "декабрь"
        };   
        Console.WriteLine($"\nЧерез {n} месяцев и 2 дня будет {months[monthNumber - 1]}");
        Console.ReadKey();
    }
}