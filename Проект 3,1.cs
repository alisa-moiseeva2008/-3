using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 1. Вычисление логических выражений");
        Console.WriteLine("Введите значения логических величин (true/false):"); 
        Console.Write("A = ");
        bool A = bool.Parse(Console.ReadLine());       
        Console.Write("B = ");
        bool B = bool.Parse(Console.ReadLine());
        bool resultA = !(!A && !B) && A;
        Console.WriteLine($"\nа) не (не {A} и не {B}) и {A} = {resultA}");
        bool resultB = !(!A || !B) || A;
        Console.WriteLine($"б) не (не {A} или не {B}) или {A} = {resultB}");
        bool resultC = !(!A || !B) && B;
        Console.WriteLine($"в) не (не {A} или не {B}) и {B} = {resultC}");        
        Console.ReadKey();
    }
}