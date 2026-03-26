using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 25. Полное название карты");     
        Console.Write("Введите номер масти (1-4): ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Введите номер достоинства (6-14): ");
        int k = int.Parse(Console.ReadLine());
        
        if (m < 1 || m > 4 || k < 6 || k > 14)
        {
            Console.WriteLine("Ошибка: неверные номера масти или достоинства");
        }
        else
        {
            string suit = "";
            string rank = "";
            switch (m)
            {
                case 1: suit = "пики"; break;
                case 2: suit = "трефы"; break;
                case 3: suit = "бубны"; break;
                case 4: suit = "червы"; break;
            }
            switch (k)
            {
                case 6: rank = "Шестерка"; break;
                case 7: rank = "Семерка"; break;
                case 8: rank = "Восьмерка"; break;
                case 9: rank = "Девятка"; break;
                case 10: rank = "Десятка"; break;
                case 11: rank = "Валет"; break;
                case 12: rank = "Дама"; break;
                case 13: rank = "Король"; break;
                case 14: rank = "Туз"; break;
            }
            string suitInCase;
            if (k == 14) 
                suitInCase = suit;
            else if (k == 11 || k == 12 || k == 13) 
                suitInCase = suit;
            else
                suitInCase = suit;
            if (suit == "пики")
            {
                if (k == 11 || k == 12 || k == 13 || k == 14)
                    suitInCase = "пик";
                else
                    suitInCase = "пик";
            }
            else if (suit == "трефы")
                suitInCase = "треф";
            else if (suit == "бубны")
                suitInCase = "бубен";
            else if (suit == "червы")
                suitInCase = "червей";        
            Console.WriteLine($"\n{rank} {suitInCase}");
        }
        Console.ReadKey();
    }
}