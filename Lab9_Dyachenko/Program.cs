using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Lab9_Dyachenko
{
    public class Car
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Engine { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public Car(string brand, string model, int year, string engine, decimal price)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Engine = engine;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Brand} {Model} ({Year}) | Двигун: {Engine} | Ціна: {Price:F2} $";
        }
    }

    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            List<Car> cars = new List<Car>
            {
                new Car("Toyota", "Camry", 2022, "2.5 Hybrid", 31500m),
                new Car("BMW", "X5", 2023, "3.0 Turbo", 68900m),
                new Car("Toyota", "RAV4", 2021, "2.0 Petrol", 27800m),
                new Car("Audi", "A4", 2020, "2.0 TFSI", 29400m),
                new Car("BMW", "330i", 2022, "2.0 Turbo", 44200m),
                new Car("Volkswagen", "Golf", 2019, "1.5 TSI", 18500m),
                new Car("Toyota", "Corolla", 2023, "1.8 Hybrid", 24600m)
            };

            string targetBrand = "BMW";

            var carsByBrand = cars
                .Where(c => c.Brand.Equals(targetBrand, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Console.WriteLine($"=== Автомобілі марки \"{targetBrand}\" ===");
            foreach (var car in carsByBrand)
                Console.WriteLine(car);

            var sortedByPriceAsc = cars
                .OrderBy(c => c.Price)
                .ThenBy(c => c.Brand)
                .ToList();

            Console.WriteLine("\n=== Автомобілі, відсортовані за ціною (за зростанням) ===");
            foreach (var car in sortedByPriceAsc)
                Console.WriteLine(car);

            Car? mostExpensiveCar = cars.MaxBy(c => c.Price);

            Console.WriteLine("\n=== Найдорожчий автомобіль ===");
            Console.WriteLine(mostExpensiveCar != null ? mostExpensiveCar.ToString() : "Список порожній");

            decimal averagePrice = cars.Average(c => c.Price);

            Console.WriteLine("\n=== Середня ціна автомобілів ===");
            Console.WriteLine($"Середня ціна: {averagePrice:F2} $");

            var groupedByBrand = cars
                .GroupBy(c => c.Brand)
                .OrderBy(g => g.Key);

            Console.WriteLine("\n=== Групування автомобілів за маркою ===");
            foreach (var group in groupedByBrand)
            {
                Console.WriteLine($"Марка: {group.Key} (кількість: {group.Count()})");
                foreach (var car in group)
                    Console.WriteLine($"   - {car.Model} ({car.Year}), {car.Engine}, {car.Price:F2} $");
            }
        }
    }
}