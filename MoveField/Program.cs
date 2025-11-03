using System;

class Program
{
    static void Main()
    {
        var customerBefore = new CustomerBefore();
        var accountBefore = new AccountBefore(customerBefore);

        var accountAfter = new AccountAfter();
        var customerAfter = new CustomerAfter(accountAfter);

        Console.WriteLine("=== Before Refactoring ===");
        Console.WriteLine($"Discount: {accountBefore.GetDiscount(1000)}");

        Console.WriteLine("=== After Refactoring ===");
        Console.WriteLine($"Discount: {customerAfter.GetDiscount(1000)}");
    }
}
