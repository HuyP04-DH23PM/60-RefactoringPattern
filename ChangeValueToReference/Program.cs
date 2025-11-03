using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var order1Before = new OrderBefore("Huy");
        var order2Before = new OrderBefore("Huy");
        order1Before.PrintOrder();
        order2Before.PrintOrder();
        Console.WriteLine($"Are customers same? {ReferenceEquals(order1Before, order2Before)}");

        Console.WriteLine("\n=== After Refactoring ===");
        var order1After = new OrderAfter("Huy");
        var order2After = new OrderAfter("Huy");
        order1After.PrintOrder();
        order2After.PrintOrder();
        Console.WriteLine($"Are customers same? {ReferenceEquals(order1After, order2After)}");
    }
}
