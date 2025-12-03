using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        
        
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        var squaredNumbers = numbers.Select(n => n * n);

        Console.WriteLine("Squared Numbers:");
        foreach (var n in squaredNumbers)
        {
            Console.WriteLine(n);
        }


     
        List<Book> books = new List<Book>
        {
            new Book { Title = "C# Basics", Price = 800 },
            new Book { Title = "Advanced C#", Price = 1500 },
            new Book { Title = "LINQ Mastery", Price = 1200 }
        };

        var premiumBooks = books.Where(b => b.Price > 1000);

        Console.WriteLine("\nBooks priced above Rs. 1000:");
        foreach (var b in premiumBooks)
        {
            Console.WriteLine(b.Title + " - Rs. " + b.Price);
        }


       
        List<Student> students = new List<Student>
        {
            new Student { Name = "Sandhya" },
            new Student { Name = "Ciza" },
            new Student { Name = "Prakriti" },
            new Student { Name = "Roshika" },
            new Student { Name = "Sonika" }
        };

        var sortedStudents = students.OrderBy(s => s.Name);

        Console.WriteLine("\nStudents sorted alphabetically:");
        foreach (var s in sortedStudents)
        {
            Console.WriteLine(s.Name);
        }
    }
}


// Model Classes
public class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

public class Student
{
    public string Name { get; set; }
}
