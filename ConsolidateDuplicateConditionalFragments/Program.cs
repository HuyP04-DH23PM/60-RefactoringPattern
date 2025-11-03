// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var before = new OrderProcessorBefore();
        before.ProcessOrder();

        Console.WriteLine("\n=== After Refactoring ===");
        var after = new OrderProcessorAfter();
        after.ProcessOrder();
    }
}
