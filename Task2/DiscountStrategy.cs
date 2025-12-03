public delegate double DiscountStrategy(double price);

public class Discount
{
    public static double FestivalDiscount(double price) => price - (price * 0.20);
    public static double SeasonalDiscount(double price) => price - (price * 0.10);
    public static double NoDiscount(double price) => price;

    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }
}
