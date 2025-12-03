using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        var squared = numbers.Select(n => n * n);
        foreach (var n in squared)
            Console.WriteLine(n);

        List<Book> books = new List<Book>
        {
            new Book { Title = "C#", Price = 800 },
            new Book { Title = "Java", Price = 1500 },
            new Book { Title = "LINQ", Price = 1200 }
        };
        var filteredBooks = books.Where(b => b.Price > 1000);
        foreach (var b in filteredBooks)
            Console.WriteLine(b.Title + " " + b.Price);

        List<Student> students = new List<Student>
        {
            new Student { Name = "Sandy" },
            new Student { Name = "Paku" },
            new Student { Name = "Roshi" }
        };
        var sorted = students.OrderBy(s => s.Name);
        foreach (var s in sorted)
            Console.WriteLine(s.Name);

        List<CashierSales> salesList = new List<CashierSales>
        {
            new CashierSales { CashierName = "A", Sales = 5000 },
            new CashierSales { CashierName = "B", Sales = 8000 },
            new CashierSales { CashierName = "C", Sales = 3000 },
            new CashierSales { CashierName = "D", Sales = 9000 }
        };

        Console.WriteLine(salesList.Count());
        Console.WriteLine(salesList.Sum(s => s.Sales));
        Console.WriteLine(salesList.Max(s => s.Sales));
        Console.WriteLine(salesList.Min(s => s.Sales));
        Console.WriteLine(salesList.Average(s => s.Sales));

        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Raju", Age = 17 },
            new Applicant { Name = "Sita", Age = 19 }
        };

        Console.WriteLine(applicants.Any(a => a.Age < 18));
        Console.WriteLine(applicants.All(a => a.Age > 16));

        List<Song> songs = new List<Song>
        {
            new Song { Title = "A", DurationSec = 180 },
            new Song { Title = "B", DurationSec = 250 },
            new Song { Title = "C", DurationSec = 700 }
        };

        Console.WriteLine(songs.First().Title);
        Console.WriteLine(songs.Last().Title);
        Console.WriteLine(songs.First(s => s.DurationSec > 240).Title);

        var longSong = songs.FirstOrDefault(s => s.DurationSec > 600);
        if (longSong != null)
            Console.WriteLine(longSong.Title);
    }
}

class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

class Student
{
    public string Name { get; set; }
}

class CashierSales
{
    public string CashierName { get; set; }
    public int Sales { get; set; }
}

class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Song
{
    public string Title { get; set; }
    public int DurationSec { get; set; }
}
