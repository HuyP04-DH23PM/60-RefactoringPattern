using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var before = new IntervalWindowBefore();
        before.OnStartFieldChanged("2025-10-01");
        before.OnEndFieldChanged("2025-10-20");

        Console.WriteLine("\n=== After Refactoring ===");
        var after = new IntervalWindowAfter();
        after.OnStartFieldChanged("2025-10-01");
        after.OnEndFieldChanged("2025-10-20");
    }
}
