// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var orderBefore1 = new OrderBefore { Customer = new CustomerBefore() };
        var orderBefore2 = new OrderBefore { Customer = null };

        var beforeExample = new NullObjectExampleBefore();
        beforeExample.ProcessOrder(orderBefore1);
        beforeExample.ProcessOrder(orderBefore2);

        Console.WriteLine("\n=== After Refactoring ===");
        var orderAfter1 = new OrderAfter { Customer = new RealCustomer() };
        var orderAfter2 = new OrderAfter { Customer = null };

        var afterExample = new NullObjectExampleAfter();
        afterExample.ProcessOrder(orderAfter1);
        afterExample.ProcessOrder(orderAfter2);
    }
}
