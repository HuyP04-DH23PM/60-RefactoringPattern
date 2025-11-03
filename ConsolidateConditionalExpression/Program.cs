// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var before = new DisabilityCalculatorBefore();
        Console.WriteLine($"Disability Amount: {before.DisabilityAmount()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var after = new DisabilityCalculatorAfter();
        Console.WriteLine($"Disability Amount: {after.DisabilityAmount()}");
    }
}
