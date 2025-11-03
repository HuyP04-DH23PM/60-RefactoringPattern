using System;

class Program
{
    static void Main()
    {
        var before = new RangeBefore(5, 10);
        var after = new RangeAfter(5, 10);

        Console.WriteLine("=== Before Refactoring ===");
        before.PrintInfo();
        Console.WriteLine($"Includes(7): {before.Includes(7)}");

        Console.WriteLine("=== After Refactoring ===");
        after.PrintInfo();
        Console.WriteLine($"Includes(7): {after.Includes(7)}");
    }
}
