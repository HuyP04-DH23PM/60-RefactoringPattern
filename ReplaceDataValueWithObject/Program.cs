using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var orderBefore = new OrderBefore("Huy");
        orderBefore.PrintOrder();

        Console.WriteLine("\n=== After Refactoring ===");
        var customer = new Customer("Huy");
        var orderAfter = new OrderAfter(customer);
        orderAfter.PrintOrder();
    }
}
