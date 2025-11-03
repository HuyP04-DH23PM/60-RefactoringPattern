// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var oldCustomer = new CustomerBefore("MyShop");
        Console.WriteLine(oldCustomer.GetContact());

        Console.WriteLine("\n=== After Refactoring ===");
        var newCustomer = new CustomerAfter("MyShop");

        var dayContact = newCustomer.GetContact(new DateTime(2025, 11, 3, 10, 0, 0)); // 10 AM
        var nightContact = newCustomer.GetContact(new DateTime(2025, 11, 3, 22, 0, 0)); // 10 PM

        Console.WriteLine($"Day contact: {dayContact}");
        Console.WriteLine($"Night contact: {nightContact}");
    }
}
