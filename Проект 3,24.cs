using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 24. Определение достоинства карты"); 
        Console.Write("Введите номер карты (6-14): ");
        int k = int.Parse(Console.ReadLine());
        if (k < 6 || k > 14)
        {
            Console.WriteLine("Ошибка: номер должен быть от 6 до 14");
        }
        else
        {
            string rank;
            switch (k)
            {
                case 6: rank = "шестерка"; break;
                case 7: rank = "семерка"; break;
                case 8: rank = "восьмерка"; break;
                case 9: rank = "девятка"; break;
                case 10: rank = "десятка"; break;
                case 11: rank = "валет"; break;
                case 12: rank = "дама"; break;
                case 13: rank = "король"; break;
                case 14: rank = "туз"; break;
                default: rank = "неизвестно"; break;
            }
            
            Console.WriteLine($"\nКарта с номером {k} - это {rank}");
        }
        Console.ReadKey();
    }
}