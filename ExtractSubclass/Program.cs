// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var alice = new EmployeeBefore("Alice", 50);
        var paintJob = new JobItemBefore(100, 3);
        var laborJob = new JobItemBefore(alice, 5);
        Console.WriteLine($"Paint Job Total: {paintJob.GetTotalPrice()}");
        Console.WriteLine($"Labor Job Total: {laborJob.GetTotalPrice()} (Employee: {laborJob.GetEmployee().GetName()})");

        Console.WriteLine("\n=== After Refactoring ===");
        var bob = new EmployeeAfter("Bob", 60);
        var paintJobAfter = new JobItemAfter(120, 3);
        var laborJobAfter = new LaborItemAfter(bob, 5);
        Console.WriteLine($"Paint Job Total: {paintJobAfter.GetTotalPrice()}");
        Console.WriteLine($"Labor Job Total: {laborJobAfter.GetTotalPrice()} (Employee: {laborJobAfter.GetEmployee().GetName()})");
    }
}
