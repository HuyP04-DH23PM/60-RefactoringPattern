using System;

class Program
{
    static void Main()
    {
        var usd1 = new CurrencyBefore("USD");
        var usd2 = new CurrencyBefore("USD");

        Console.WriteLine("=== Before Refactoring ===");
        Console.WriteLine($"usd1 == usd2 ? {ReferenceEquals(usd1, usd2)}"); // ❌ khác nhau vì là 2 tham chiếu

        var customerBefore = new CustomerBefore("Huy", usd1);
        customerBefore.PrintInfo();

        Console.WriteLine("\n=== After Refactoring ===");
        var customerAfter1 = new CustomerAfter("Huy", "USD");
        var customerAfter2 = new CustomerAfter("Huy", "USD");

        Console.WriteLine($"customerAfter1.Currency == customerAfter2.Currency ? {customerAfter1.Equals(customerAfter2)}"); // ✅ giống nhau vì so sánh theo giá trị
        customerAfter1.PrintInfo();
    }
}
