using System;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 3. Логические выражения с X и Y");
        Console.WriteLine("Введите значения логических величин (true/false):");       
        Console.Write("X = ");
        bool X = bool.Parse(Console.ReadLine());       
        Console.Write("Y = ");
        bool Y = bool.Parse(Console.ReadLine());  
        Console.WriteLine($"\nX={X}, Y={Y}\n");
        bool resultA = !(X || Y) || (Y == X);
        Console.WriteLine($"а) ({X} ∨ {Y}) → ({Y} ≡ {X}) = {resultA}");
        bool resultB = (X || Y) == (Y && X);
        Console.WriteLine($"б) ({X} ∨ {Y}) ≡ ({Y} ∧ {X}) = {resultB}");
        bool resultC = (X && Y) || (!Y || X);
        Console.WriteLine($"в) ({X} ∧ {Y}) ∨ ({Y} → {X}) = {resultC}");
        bool resultD = !(X == Y) || Y;
        Console.WriteLine($"г) ({X} ≡ {Y}) → {Y} = {resultD}");
        Console.Write("\nВведите Z (для д, е, ж, з): ");
        bool Z = bool.Parse(Console.ReadLine());
        bool resultE = !(X || Y) || (Z == X);
        Console.WriteLine($"д) ({X} ∨ {Y}) → ({Z} ≡ {X}) = {resultE}");
        bool resultF = (X == (Z || Y)) || ((!X || Z) && (!Y || X));
        Console.WriteLine($"е) ({X} ≡ ({Z} ∨ {Y})) ∨ (({X}→ {Z}) ∧ ({Y} → {X})) = {resultF}");
        bool resultG = !Y || (Z == X);
        Console.WriteLine($"ж) {Y} → ({Z} ≡ {X}) = {resultG}");
        bool resultH = X == (!Y || Z);
        Console.WriteLine($"з) {X} ≡ ({Y} → {Z}) = {resultH}");   
        Console.ReadKey();
    }
}