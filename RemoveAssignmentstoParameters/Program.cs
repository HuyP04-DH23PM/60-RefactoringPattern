using System;

class Program
{
    static void Main()
    {
        var before = new DiscountBefore();
        var after = new DiscountAfter();

        Console.WriteLine("=== Before Refactoring ===");
        Console.WriteLine(before.Discount(100, 60));

        Console.WriteLine("=== After Refactoring ===");
        Console.WriteLine(after.Discount(100, 60));
    }
}
