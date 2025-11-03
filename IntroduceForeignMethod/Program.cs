using System;

class Program
{
    static void Main()
    {
        var before = new ReportBefore();
        var after = new ReportAfter();

        Console.WriteLine("=== Before Refactoring ===");
        before.SendReport();

        Console.WriteLine("=== After Refactoring ===");
        after.SendReport();
    }
}
