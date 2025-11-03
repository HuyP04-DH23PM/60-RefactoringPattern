// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var before1 = new EmployeeBefore(new ProjectBefore(), -1);
        Console.WriteLine($"Expense Limit: {before1.GetExpenseLimit()}");

        var before2 = new EmployeeBefore(null, 500);
        Console.WriteLine($"Expense Limit: {before2.GetExpenseLimit()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var after1 = new EmployeeAfter(new ProjectAfter(), -1);
        Console.WriteLine($"Expense Limit: {after1.GetExpenseLimit()}");

        var after2 = new EmployeeAfter(null, 500);
        Console.WriteLine($"Expense Limit: {after2.GetExpenseLimit()}");

        // ❌ Gây lỗi assertion (chỉ chạy trong Debug)
        // var after3 = new EmployeeAfter(null, -1);
        // Console.WriteLine(after3.GetExpenseLimit());
    }
}
