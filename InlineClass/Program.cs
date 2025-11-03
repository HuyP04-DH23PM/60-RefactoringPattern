using System;

class Program
{
    static void Main()
    {
        var before = new PersonBefore("Huy", "0296", "1234567");
        var after = new PersonAfter("Huy", "0296", "1234567");

        Console.WriteLine("=== Before Refactoring ===");
        before.PrintInfo();

        Console.WriteLine("=== After Refactoring ===");
        after.PrintInfo();
    }
}
