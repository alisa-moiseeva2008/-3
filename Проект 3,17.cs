using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 17. Работа с прямоугольниками");
        Console.WriteLine("Прямоугольники со сторонами, параллельными осям координат");
        Console.WriteLine("\n--- Первый прямоугольник ---");
        Console.Write("Введите x левого нижнего угла: ");
        int x1 = int.Parse(Console.ReadLine()); 
        Console.Write("Введите y левого нижнего угла: ");
        int y1 = int.Parse(Console.ReadLine());
        Console.Write("Введите ширину: ");
        int width1 = int.Parse(Console.ReadLine());
        Console.Write("Введите высоту: ");
        int height1 = int.Parse(Console.ReadLine());
        Console.WriteLine("\n--- Второй прямоугольник ---");
        Console.Write("Введите x левого нижнего угла: ");
        int x2 = int.Parse(Console.ReadLine());
        Console.Write("Введите y левого нижнего угла: ");
        int y2 = int.Parse(Console.ReadLine());
        Console.Write("Введите ширину: ");
        int width2 = int.Parse(Console.ReadLine());
        Console.Write("Введите высоту: ");
        int height2 = int.Parse(Console.ReadLine());
        int x1_right = x1 + width1;
        int y1_top = y1 + height1;
        int x2_right = x2 + width2;
        int y2_top = y2 + height2;
        Console.WriteLine($"\nПервый прямоугольник: [({x1}, {y1}), ({x1_right}, {y1_top})]");
        Console.WriteLine($"Второй прямоугольник: [({x2}, {y2}), ({x2_right}, {y2_top})]");
        bool firstInsideSecond = (x1 >= x2) && (x1_right <= x2_right) && 
                                 (y1 >= y2) && (y1_top <= y2_top);
        Console.WriteLine($"\nа) Все точки первого прямоугольника принадлежат второму: {firstInsideSecond}");
        bool secondInsideFirst = (x2 >= x1) && (x2_right <= x1_right) && 
                                  (y2 >= y1) && (y2_top <= y1_top);
        if (firstInsideSecond)
            Console.WriteLine("б) Первый прямоугольник полностью внутри второго");
        else if (secondInsideFirst)
            Console.WriteLine("б) Второй прямоугольник полностью внутри первого");
        else
            Console.WriteLine("б) Ни один прямоугольник не содержит другой полностью");
        bool intersect = !(x1_right < x2 || x2_right < x1 || y1_top < y2 || y2_top < y1);
        Console.WriteLine($"в) Прямоугольники пересекаются: {intersect}");      
        Console.ReadKey();
    }
}