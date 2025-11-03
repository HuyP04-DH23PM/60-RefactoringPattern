using System;

class Program
{
    static void Main()
    {
        var after = new ClientAfter();

        Console.WriteLine("=== After Refactoring ===");
        after.SendReport();
    }
}
