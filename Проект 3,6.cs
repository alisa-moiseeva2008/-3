using System;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 6. Проверка условий для целых чисел");       
        Console.Write("Введите целое число A: ");
        int A = int.Parse(Console.ReadLine());       
        Console.WriteLine($"\nA = {A}\n");
        bool resultA = A % 2 == 0 || A % 3 == 0;
        Console.WriteLine($"а) А кратно двум или трем: {resultA}");
        bool resultB = A % 3 != 0 && A % 10 == 0;
        Console.WriteLine($"б) А не кратно трем и оканчивается нулем: {resultB}");    
        Console.WriteLine("\n--- Для N ---");      
        Console.Write("Введите целое число N: ");
        int N = int.Parse(Console.ReadLine());   
        Console.WriteLine($"\nN = {N}\n");
        bool resultC = N % 5 == 0 || N % 7 == 0;
        Console.WriteLine($"а) N кратно пяти или семи: {resultC}");
        bool resultD = N % 4 == 0 && N % 10 != 0;
        Console.WriteLine($"б) N кратно четырем и не оканчивается нулем: {resultD}");   
        Console.ReadKey();
    }
}