using System;
using System.Collections.Generic;
using System.Linq;

class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    public Car(string brand, string model, int year, int mileage)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Mileage = mileage;
    }
    public void DisplayInfo() => Console.WriteLine($"{Brand} {Model} ({Year}) - {Mileage} км");
    public bool IsOld() => Year < 2015;
}
class Program
{
    static void Main() 
    {
        List<Car> cars = new List<Car>();
        
        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine($"Автомобил {i + 1}:");
            Console.Write("Марка: "); string brand = Console.ReadLine();
            Console.Write("Модел: "); string model = Console.ReadLine();
            Console.Write("Година: "); int year = int.Parse(Console.ReadLine());
            Console.Write("Километри: "); int mileage = int.Parse(Console.ReadLine());
            cars.Add(new Car(brand, model, year, mileage));
        }
        Console.WriteLine("\nВсички автомобили:");
        cars.ForEach(c => c.DisplayInfo());
        Console.WriteLine("\nСтари автомобили (преди 2015 г.):");
        cars.Where(c => c.IsOld()).ToList().ForEach(c => c.DisplayInfo());

        Console.WriteLine($"\nСреден пробег: {cars.Average(c => c.Mileage):F2} км");
        Console.WriteLine(":)))))))))))))))))))");
    }
}
