using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var customerBefore = new CustomerBefore("Huy");
        var orderBefore = new OrderBefore(customerBefore);
        orderBefore.PrintOrder();

        Console.WriteLine("\n=== After Refactoring ===");
        var customerAfter = new CustomerAfter("Huy");
        var order1 = new OrderAfter(customerAfter);
        var order2 = new OrderAfter(customerAfter);

        order1.PrintOrder();
        order2.PrintOrder();

        Console.WriteLine("\nOrders of customer Huy:");
        foreach (var order in customerAfter.GetOrders())
        {
            Console.WriteLine(" - Order instance: " + order.GetHashCode());
        }
    }
}
