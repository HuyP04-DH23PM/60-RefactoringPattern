// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var personBefore = new PersonBefore("Alice");
        var employeeBefore = new EmployeeBefore(personBefore);
        employeeBefore.ShowRole();
        employeeBefore.Introduce(); // delegate gọi qua PersonBefore

        Console.WriteLine("\n=== After Refactoring ===");
        var employeeAfter = new EmployeeAfter("Bob", "Finance");
        employeeAfter.ShowRole();
        employeeAfter.Introduce(); // kế thừa trực tiếp từ PersonAfter
    }
}
