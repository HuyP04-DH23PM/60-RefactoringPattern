// Program.cs
using System;

class Program
{
    static void Main()
    {
        var before = new EnergyCalculatorBefore();
        var after = new EnergyCalculatorAfter();

        Console.WriteLine("=== Before Refactoring ===");
        Console.WriteLine($"Winter month (1): {before.CalculateCharge(1, 100)}");
        Console.WriteLine($"Summer month (7): {before.CalculateCharge(7, 100)}");

        Console.WriteLine("\n=== After Refactoring ===");
        Console.WriteLine($"Winter month (1): {after.CalculateCharge(1, 100)}");
        Console.WriteLine($"Summer month (7): {after.CalculateCharge(7, 100)}");
    }
}
