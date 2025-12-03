using System;

class Program
{
    static void Main(string[] args)
    {
        int[] data = { 5, 8, 12, 3, 15, 20, 7 };

        Console.WriteLine("Even Numbers:");
        NumberProcessor.ProcessNumbers(data, n => n % 2 == 0);

        Console.WriteLine("Numbers Greater Than 10:");
        NumberProcessor.ProcessNumbers(data, n => n > 10);
    }
}
