using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Split Temporary Variable ===\n");

        var before = new RectangleBefore(5, 3);
        Console.WriteLine("Before Refactoring:");
        before.PrintValues();

        var after = new RectangleAfter(5, 3);
        Console.WriteLine("\nAfter Refactoring:");
        after.PrintValues();

        Console.WriteLine("\n✅ Kết thúc demo Split Temporary Variable");
    }
}
