// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var emp = new EmployeeBefore("Alice", 30000);
        var sales = new SalesmanBefore("Bob", 35000);
        emp.ShowInfo();
        sales.ShowInfo();

        Console.WriteLine("\n=== After Refactoring ===");
        var employee1 = new EmployeeAfter("Alice", 30000, "Developer");
        var employee2 = new EmployeeAfter("Bob", 35000, "Salesman");
        employee1.ShowInfo();
        employee2.ShowInfo();
    }
}
