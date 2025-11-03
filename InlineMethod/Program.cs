using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Inline Method ===\n");

        var before = new PizzaDeliveryBefore(7);
        Console.WriteLine("Before Refactoring:");
        Console.WriteLine($"Rating = {before.GetRating()}");

        var after = new PizzaDeliveryAfter(7);
        Console.WriteLine("\nAfter Refactoring:");
        Console.WriteLine($"Rating = {after.GetRating()}");

        Console.WriteLine("\n✅ Kết thúc demo Inline Method");
    }
}
