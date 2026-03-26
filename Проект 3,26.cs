using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 26. Определение дня недели для k-го дня года"); 
        Console.Write("Введите номер дня года (1-365): ");
        int k = int.Parse(Console.ReadLine());
        if (k < 1 || k > 365)
        {
            Console.WriteLine("Ошибка: день должен быть от 1 до 365");
        }
        else
        {
            string[] days = { "понедельник", "вторник", "среда", "четверг", "пятница", "суббота", "воскресенье" };
            int dayOfWeekA = ((k - 1) % 7) + 1;
            Console.WriteLine($"\nа) 1 января - понедельник:");
            Console.WriteLine($"   {k}-й день года - {days[dayOfWeekA - 1]}");
            Console.Write("\nб) Введите номер дня недели для 1 января (1-7): ");
            int d = int.Parse(Console.ReadLine());
            if (d < 1 || d > 7)
            {
                Console.WriteLine("   Ошибка: день должен быть от 1 до 7");
            }
            else
            {
                int dayOfWeekB = ((k - 1) % 7 + d - 1) % 7 + 1;
                Console.WriteLine($"   {k}-й день года - {days[dayOfWeekB - 1]}");
            }
        }
        Console.ReadKey();
    }
}