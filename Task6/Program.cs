using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        List<TourBooking> tours = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Sandhya", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
            new TourBooking { CustomerName = "Ciza", Destination = "Bangkok", Price = 25000, DurationInDay = 5, IsInternational = true },
            new TourBooking { CustomerName = "Sarita", Destination = "Chitwan", Price = 12000, DurationInDay = 5, IsInternational = false },
            new TourBooking { CustomerName = "Paku", Destination = "Dubai", Price = 40000, DurationInDay = 7, IsInternational = true }
        };

        var filtered = tours
            .Where(t => t.Price > 10000 && t.DurationInDay > 4)
            .Select(t => new
            {
                t.CustomerName,
                t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                t.Price
            })
            .OrderBy(t => t.Category)
            .ThenBy(t => t.Price);

        foreach (var t in filtered)
        {
            Console.WriteLine($"{t.CustomerName} - {t.Destination} - {t.Category} - {t.Price}");
        }
    }
}

class TourBooking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }
}
