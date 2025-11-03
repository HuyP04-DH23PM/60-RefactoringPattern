// Program.cs
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var emp = new EmployeeBefore("Alice", "IT", 50000, true);
        emp.ShowInfo();
        // ❌ Không thể tái sử dụng cho Freelancer hay Contractor

        Console.WriteLine("\n=== After Refactoring ===");
        List<IBillableAfter> billables = new List<IBillableAfter>
        {
            new EmployeeAfter("Bob", "Finance", 60000, false),
            new FreelancerAfter("Charlie", 300, true)
        };

        foreach (var b in billables)
        {
            PrintBillingSummary(b);
        }
    }

    static void PrintBillingSummary(IBillableAfter person)
    {
        string skill = person.HasSpecialSkill() ? "Has special skill" : "No special skill";
        Console.WriteLine($"Billing rate: {person.GetRate()} - {skill}");
    }
}
