// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var oldAcc = new AccountBefore(100);
        int result = oldAcc.Withdraw(150);
        if (result == -1)
            Console.WriteLine("Withdraw failed: insufficient funds.");
        else
            Console.WriteLine("Withdraw successful!");
        Console.WriteLine($"Balance: {oldAcc.GetBalance()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var newAcc = new AccountAfter(100);
        try
        {
            newAcc.Withdraw(150);
            Console.WriteLine("Withdraw successful!");
        }
        catch (BalanceException ex)
        {
            Console.WriteLine($"Withdraw failed: {ex.Message}");
        }
        Console.WriteLine($"Balance: {newAcc.GetBalance()}");
    }
}
