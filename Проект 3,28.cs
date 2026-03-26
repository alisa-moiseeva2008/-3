using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 28. Определение предыдущего и следующего дня");
        Console.WriteLine("Год не високосный");
        int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        string[] months = {
            "января", "февраля", "марта", "апреля", "мая", "июня",
            "июля", "августа", "сентября", "октября", "ноября", "декабря"
        };
        Console.Write("Введите номер месяца (1-12): ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Введите число: ");
        int n = int.Parse(Console.ReadLine());ы
        if (m < 1 || m > 12 || n < 1 || n > daysInMonth[m - 1])
        {
            Console.WriteLine("Ошибка: неверная дата");
        }
        else
        {
            Console.WriteLine($"\nТекущая дата: {n} {months[m - 1]}");
            int prevDay, prevMonth;   
            if (n > 1)
            {
                prevDay = n - 1;
                prevMonth = m;
            }
            else
            {
                prevMonth = m - 1;
                prevDay = daysInMonth[prevMonth - 1];
            }           
            Console.WriteLine($"а) Предыдущий день: {prevDay} {months[prevMonth - 1]}");
            int nextDay, nextMonth;         
            if (n < daysInMonth[m - 1])
            {
                nextDay = n + 1;
                nextMonth = m;
            }
            else
            {
                nextMonth = m + 1;
                nextDay = 1;
            }   
            Console.WriteLine($"б) Следующий день: {nextDay} {months[nextMonth - 1]}");
        }       
        Console.ReadKey();
    }
}