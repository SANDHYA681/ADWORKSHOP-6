using System;

class Program
{
    static void Main(string[] args)
    {
        Calculate calc = Calculator.Add;
        Console.WriteLine("Add Result: " + calc(10, 5));

        calc = Calculator.Subtract;
        Console.WriteLine("Subtract Result: " + calc(10, 5));

        double price = 1000;

        DiscountStrategy ds;

        ds = Discount.FestivalDiscount;
        Console.WriteLine("Festival Discount Price: " + ds(price));

        ds = Discount.SeasonalDiscount;
        Console.WriteLine("Seasonal Discount Price: " + ds(price));

        ds = Discount.NoDiscount;
        Console.WriteLine("No Discount Price: " + ds(price));

        Console.WriteLine("Final Price (Festival): " +
            Discount.CalculateFinalPrice(price, Discount.FestivalDiscount));

        Console.WriteLine("Final Price (Seasonal): " +
            Discount.CalculateFinalPrice(price, Discount.SeasonalDiscount));

        Console.WriteLine("Final Price (No Discount): " +
            Discount.CalculateFinalPrice(price, Discount.NoDiscount));

        

        double lambdaFinal = Discount.CalculateFinalPrice(price, p => p - (p * 0.30));

        Console.WriteLine("Final Price (30% Lambda): " + lambdaFinal);
    }
}
