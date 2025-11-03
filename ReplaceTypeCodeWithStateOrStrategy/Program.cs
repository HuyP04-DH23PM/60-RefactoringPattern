using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var e1 = new Employee_Before("Alice", Employee_Before.ENGINEER);
        var e2 = new Employee_Before("Bob", Employee_Before.SALESMAN);
        Console.WriteLine(e1);
        Console.WriteLine(e2);

        Console.WriteLine("\n=== After Refactoring ===");
        var emp1 = new Employee_After("Alice", new EngineerType());
        var emp2 = new Employee_After("Bob", new SalesmanType());
        Console.WriteLine(emp1);
        Console.WriteLine(emp2);
    }
}
