// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var oldCustomer = new CustomerBefore("MyShop");
        Console.WriteLine(oldCustomer.GetContact(DateTime.Now)); // vẫn truyền date nhưng vô nghĩa

        Console.WriteLine("\n=== After Refactoring ===");
        var newCustomer = new CustomerAfter("MyShop");
        Console.WriteLine(newCustomer.GetContact());
    }
}
