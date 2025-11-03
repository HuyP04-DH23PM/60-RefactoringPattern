// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var e1 = new EmployeeBefore(isDead: false, isSeparated: true, isRetired: false);
        Console.WriteLine($"Separated employee: {e1.GetPayAmount()}");

        var e2 = new EmployeeBefore(isDead: false, isSeparated: false, isRetired: true);
        Console.WriteLine($"Retired employee: {e2.GetPayAmount()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var a1 = new EmployeeAfter(isDead: false, isSeparated: true, isRetired: false);
        Console.WriteLine($"Separated employee: {a1.GetPayAmount()}");

        var a2 = new EmployeeAfter(isDead: false, isSeparated: false, isRetired: true);
        Console.WriteLine($"Retired employee: {a2.GetPayAmount()}");
    }
}
