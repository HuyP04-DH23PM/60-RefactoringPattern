using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var before = new PerformanceBefore();
        before.PrintPerformance();

        Console.WriteLine("\n=== After Refactoring ===");
        var after = new PerformanceAfter();
        after.PrintPerformance();
    }
}
