// Program.cs
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var emp = new EmployeeBefore("Alice", 50000, "E01");
        var dep = new DepartmentBefore("IT Department", 200000, 5);
        Console.WriteLine($"Employee: {emp.GetName()} - Annual Cost: {emp.GetAnnualCost()}");
        Console.WriteLine($"Department: {dep.GetName()} - Total Cost: {dep.GetTotalAnnualCost()}");

        Console.WriteLine("\n=== After Refactoring ===");
        List<PartyAfter> parties = new List<PartyAfter>
        {
            new EmployeeAfter("Bob", 60000, "E02"),
            new DepartmentAfter("Finance", 250000, 8)
        };

        foreach (var p in parties)
        {
            Console.WriteLine($"Party: {p.GetName()}, Annual Cost: {p.GetAnnualCost()}");
        }
    }
}
