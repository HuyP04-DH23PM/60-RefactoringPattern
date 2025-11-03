// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var oldCustomer = new CustomerBefore("John", "Smith");
        Console.WriteLine($"Second name: {oldCustomer.GetSnm()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var newCustomer = new CustomerAfter("John", "Smith");
        Console.WriteLine($"Second name: {newCustomer.GetSecondName()}");
    }
}
