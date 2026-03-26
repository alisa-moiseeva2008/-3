using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 23. Размещение прямоугольников на столе");  
        Console.WriteLine("Введите размеры стола (a x b, a > b):");
        Console.Write("a = ");
        int a = int.Parse(Console.ReadLine()); 
        Console.Write("b = ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine("\nВведите размеры картонного прямоугольника (c x d, c > d):");
        Console.Write("c = ");
        int c = int.Parse(Console.ReadLine());
        Console.Write("d = ");
        int d = int.Parse(Console.ReadLine());
        Console.WriteLine($"\nСтол: {a} x {b}");
        Console.WriteLine($"Прямоугольник: {c} x {d}");
        int count1 = 0;
        if (c <= a && d <= b)
            count1 = (a / c) * (b / d);
        int count2 = 0;
        if (d <= a && c <= b)
            count2 = (a / d) * (b / c); 
        Console.WriteLine($"\nПри размещении длинной стороной вдоль длинной стороны: {count1} шт.");
        Console.WriteLine($"При размещении длинной стороной вдоль короткой стороны: {count2} шт.");
        if (count1 > count2)
            Console.WriteLine("Лучше размещать длинной стороной вдоль длинной стороны стола");
        else if (count2 > count1)
            Console.WriteLine("Лучше размещать длинной стороной вдоль короткой стороны стола");
        else
            Console.WriteLine("Оба способа дают одинаковое количество");
        Console.ReadKey();
    }
}