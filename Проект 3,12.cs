using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задание 12. Сравнение расстояний");
        Console.WriteLine("1 фут = 0.305 м");  
        Console.Write("Введите расстояние в километрах: ");
        double km = double.Parse(Console.ReadLine());
        Console.Write("Введите расстояние в футах: ");
        double ft = double.Parse(Console.ReadLine());
        double ftInKm = ft * 0.000305; 
        Console.WriteLine($"\n{km} км и {ft} футов ({ftInKm} км)");
        if (km < ftInKm)
            Console.WriteLine("Расстояние в километрах меньше");
        else if (ftInKm < km)
            Console.WriteLine("Расстояние в футах меньше");
        else
            Console.WriteLine("Расстояния равны");
        Console.ReadKey();
    }
}