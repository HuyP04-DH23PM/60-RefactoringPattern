// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var oldCustomer = new CustomerBefore("Alice", 100);
        Console.WriteLine($"Initial Value: {oldCustomer.GetImmutableValue()}");
        oldCustomer.SetImmutableValue(999); // ⚠️ Cho phép thay đổi
        Console.WriteLine($"Modified Value: {oldCustomer.GetImmutableValue()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var newCustomer = new CustomerAfter("Bob", 200);
        Console.WriteLine($"Initial Value: {newCustomer.ImmutableValue}");
        // newCustomer.ImmutableValue = 999; ❌ Không thể — thuộc tính chỉ đọc
    }
}
