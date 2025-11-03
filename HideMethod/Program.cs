// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var empBefore = new EmployeeBefore("Alice");
        empBefore.AMethod(); // Có thể gọi công khai (không nên)
        empBefore.Work();

        Console.WriteLine("\n=== After Refactoring ===");
        var empAfter = new EmployeeAfter("Bob");
        // empAfter.AMethod(); ❌ Không thể gọi vì AMethod() đã bị ẩn (private)
        empAfter.Work();
    }
}
