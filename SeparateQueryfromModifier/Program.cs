// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var oldCustomer = new CustomerBefore();
        double totalBefore = oldCustomer.GetTotalOutstandingAndSetReadyForSummaries();
        Console.WriteLine($"Total outstanding: {totalBefore}");
        Console.WriteLine($"Ready for summaries? {oldCustomer.IsReadyForSummaries()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var newCustomer = new CustomerAfter();
        double totalAfter = newCustomer.GetTotalOutstanding();
        Console.WriteLine($"Total outstanding: {totalAfter}");

        newCustomer.SetReadyForSummaries();
        Console.WriteLine($"Ready for summaries? {newCustomer.IsReadyForSummaries()}");
    }
}
