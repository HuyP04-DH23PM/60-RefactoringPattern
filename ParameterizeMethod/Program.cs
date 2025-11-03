// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var empOld = new EmployeeBefore("Alice", 1000);
        empOld.FivePercentRaise();
        Console.WriteLine($"{empOld.Name}'s salary after 5% raise: {empOld.Salary}");
        empOld.TenPercentRaise();
        Console.WriteLine($"{empOld.Name}'s salary after 10% raise: {empOld.Salary}");

        Console.WriteLine("\n=== After Refactoring ===");
        var empNew = new EmployeeAfter("Bob", 1000);
        empNew.Raise(5);
        Console.WriteLine($"{empNew.Name}'s salary after 5% raise: {empNew.Salary}");
        empNew.Raise(10);
        Console.WriteLine($"{empNew.Name}'s salary after 10% raise: {empNew.Salary}");
    }
}
