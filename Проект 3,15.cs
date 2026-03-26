using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 15. Сравнение площади круга и квадрата");      
        Console.Write("Введите радиус круга R: ");
        double R = double.Parse(Console.ReadLine());  
        Console.Write("Введите сторону квадрата a: ");
        double a = double.Parse(Console.ReadLine());    
        double circleArea = Math.PI * R * R;
        double squareArea = a * a;  
        Console.WriteLine($"\nПлощадь круга: {circleArea:F2}");
        Console.WriteLine($"Площадь квадрата: {squareArea:F2}"); 
        if (circleArea > squareArea)
            Console.WriteLine("Площадь круга больше");
        else if (squareArea > circleArea)
            Console.WriteLine("Площадь квадрата больше");
        else
            Console.WriteLine("Площади равны");  
        Console.ReadKey();
    }
}