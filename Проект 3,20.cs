using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 20. Определение дня недели");
        Console.WriteLine("1 января - понедельник");  
        Console.Write("Введите номер дня года (1-365): ");
        int k = int.Parse(Console.ReadLine()); 
        if (k < 1 || k > 365)
        {
            Console.WriteLine("Ошибка: день должен быть от 1 до 365");
        }
        else
        {
            int dayOfWeek = ((k - 1) % 7) + 1;     
            string[] days = { "понедельник", "вторник", "среда", "четверг", "пятница", "суббота", "воскресенье" };        
            Console.WriteLine($"\n{k}-й день года - {days[dayOfWeek - 1]}");
            if (dayOfWeek == 6 || dayOfWeek == 7)
                Console.WriteLine("Это выходной день");
            else
                Console.WriteLine("Это рабочий день");
        }
        Console.ReadKey();
    }
}