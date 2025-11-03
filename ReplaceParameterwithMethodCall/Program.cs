// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var before = new OrderBefore(3, 20);
        Console.WriteLine($"Final Price: {before.GetFinalPrice()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var after = new OrderAfter(3, 20);
        Console.WriteLine($"Final Price: {after.GetFinalPrice()}");
    }
}
