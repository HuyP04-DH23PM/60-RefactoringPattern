using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Replace Method with Method Object ===\n");

        var before = new OrderBefore(100, 5, 0.1);
        Console.WriteLine("Before Refactoring:");
        Console.WriteLine($"Total Price = {before.Price()}");

        var after = new OrderAfter(100, 5, 0.1);
        Console.WriteLine("\nAfter Refactoring:");
        Console.WriteLine($"Total Price = {after.Price()}");

        Console.WriteLine("\n✅ Kết thúc demo Replace Method with Method Object");
    }
}
