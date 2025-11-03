using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Replace Temp with Query ===\n");

        var before = new OrderBefore(15, 120);
        Console.WriteLine("Before Refactoring:");
        Console.WriteLine($"Total = {before.CalculateTotal()}");

        var after = new OrderAfter(15, 120);
        Console.WriteLine("\nAfter Refactoring:");
        Console.WriteLine($"Total = {after.CalculateTotal()}");

        Console.WriteLine("\n✅ Kết thúc demo Replace Temp with Query");
    }
}
