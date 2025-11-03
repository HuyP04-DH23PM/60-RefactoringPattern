// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var emp1 = new EmployeeBefore(1);
        emp1.ShowInfo();

        Console.WriteLine("\n=== After Refactoring ===");
        var emp2 = EmployeeAfter.Create(2);
        emp2.ShowInfo();
    }
}
