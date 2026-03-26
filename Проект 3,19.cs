using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 19. Размещение костей домино на столе");     
        Console.WriteLine("Введите размеры стола (a x b, a > b):");
        Console.Write("a = ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("b = ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine("\nВведите размеры кости домино (c x d x e, c > d > e):");
        Console.Write("c = ");
        int c = int.Parse(Console.ReadLine()); 
        Console.Write("d = ");
        int d = int.Parse(Console.ReadLine());    
        Console.Write("e = ");
        int e = int.Parse(Console.ReadLine());  
        Console.WriteLine($"\nСтол: {a} x {b}");
        Console.WriteLine($"Кость: {c} x {d} x {e}");
        int maxCount = 0;
        string bestPlacement = "";
        if (c <= a && d <= b)
        {
            int count = (a / c) * (b / d);
            if (count > maxCount)
            {
                maxCount = count;
                bestPlacement = $"грань {c}x{d}: {c} вдоль {a}, {d} вдоль {b}";
            }
        }
        if (d <= a && c <= b)
        {
            int count = (a / d) * (b / c);
            if (count > maxCount)
            {
                maxCount = count;
                bestPlacement = $"грань {c}x{d}: {d} вдоль {a}, {c} вдоль {b}";
            }
        }
        if (c <= a && e <= b)
        {
            int count = (a / c) * (b / e);
            if (count > maxCount)
            {
                maxCount = count;
                bestPlacement = $"грань {c}x{e}: {c} вдоль {a}, {e} вдоль {b}";
            }
        }
        if (e <= a && c <= b)
        {
            int count = (a / e) * (b / c);
            if (count > maxCount)
            {
                maxCount = count;
                bestPlacement = $"грань {c}x{e}: {e} вдоль {a}, {c} вдоль {b}";
            }
        }
        if (d <= a && e <= b)
        {
            int count = (a / d) * (b / e);
            if (count > maxCount)
            {
                maxCount = count;
                bestPlacement = $"грань {d}x{e}: {d} вдоль {a}, {e} вдоль {b}";
            }
        }
        if (e <= a && d <= b)
        {
            int count = (a / e) * (b / d);
            if (count > maxCount)
            {
                maxCount = count;
                bestPlacement = $"грань {d}x{e}: {e} вдоль {a}, {d} вдоль {b}";
            }
        } 
        if (maxCount > 0)
            Console.WriteLine($"\nНаибольшее количество костей: {maxCount}\nСпособ размещения: {bestPlacement}");
        else
            Console.WriteLine("\nНевозможно разместить ни одной кости");   
        Console.ReadKey();
    }
}