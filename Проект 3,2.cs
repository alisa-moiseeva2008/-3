using System;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 2. Вычисление логических выражений с A, B, C");
        Console.WriteLine("Введите значения логических величин (true/false):");
        Console.Write("A = ");
        bool A = bool.Parse(Console.ReadLine()); 
        Console.Write("B = ");
        bool B = bool.Parse(Console.ReadLine());    
        Console.Write("C = ");
        bool C = bool.Parse(Console.ReadLine());       
        Console.WriteLine($"\nA={A}, B={B}, C={C}\n");
        bool resultA = !(A || !B && C);
        Console.WriteLine($"а) не ({A} или не {B} и {C}) = {resultA}");
        bool resultB = A && !(B && A || !C);
        Console.WriteLine($"б) {A} и не ({B} и {A} или не {C}) = {resultB}");
        bool resultC = !(!A || B && C);
        Console.WriteLine($"в) не (не {A} или {B} и {C}) = {resultC}");
        bool resultD = !(A || !B && C) || C;
        Console.WriteLine($"г) не ({A} или не {B} и {C}) или {C} = {resultD}");
        bool resultE = !(A && !B || C) && B;
        Console.WriteLine($"д) не ({A} и не {B} или {C}) и {B} = {resultE}");
        bool resultF = !(!A || B && C) || A;
        Console.WriteLine($"е) не (не {A} или {B} и {C}) или {A} = {resultF}");      
        Console.ReadKey();
    }
}