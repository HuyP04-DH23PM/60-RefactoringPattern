// Program.cs
using System;

class Program
{
    static void Main()
    {
        var start = new DateTime(2025, 1, 1);
        var end = new DateTime(2025, 3, 31);

        Console.WriteLine("=== Before Refactoring ===");
        var before = new CustomerBefore();
        before.AmountInvoicedIn(start, end);
        before.AmountReceivedIn(start, end);
        before.AmountOverdueIn(start, end);

        Console.WriteLine("\n=== After Refactoring ===");
        var after = new CustomerAfter();
        var range = new DateRange(start, end);
        after.AmountInvoicedIn(range);
        after.AmountReceivedIn(range);
        after.AmountOverdueIn(range);
    }
}
