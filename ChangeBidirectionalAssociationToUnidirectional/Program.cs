using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var customerBefore = new CustomerBefore("Huy");
        var orderBefore1 = new OrderBefore(customerBefore);
        var orderBefore2 = new OrderBefore(customerBefore);
        orderBefore1.PrintOrder();
        orderBefore2.PrintOrder();

        Console.WriteLine("\n=== After Refactoring ===");
        var customerAfter = new CustomerAfter("Huy");
        var orderAfter = new OrderAfter(customerAfter);
        orderAfter.PrintOrder();
    }
}
