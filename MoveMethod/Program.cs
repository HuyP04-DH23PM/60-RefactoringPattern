using System;

class Program
{
    static void Main()
    {
        var accountBefore = new AccountBefore();
        var bankBefore = new BankBefore();
        var accountAfter = new AccountAfter();
        var bankAfter = new BankAfter();

        double balance = 1000;

        Console.WriteLine("=== Before Refactoring ===");
        Console.WriteLine($"Interest: {bankBefore.GetInterest(accountBefore, balance)}");

        Console.WriteLine("=== After Refactoring ===");
        Console.WriteLine($"Interest: {bankAfter.CalculateInterest(accountAfter, balance)}");
    }
}
