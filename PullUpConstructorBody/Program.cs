// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var mgrBefore = new ManagerBefore("Alice", "M001", 5);
        var engBefore = new EngineerBefore("Bob", "E101", "Senior");
        mgrBefore.ShowInfo();
        engBefore.ShowInfo();

        Console.WriteLine("\n=== After Refactoring ===");
        var mgrAfter = new ManagerAfter("Alice", "M001", 5);
        var engAfter = new EngineerAfter("Bob", "E101", "Senior");
        mgrAfter.ShowInfo();
        engAfter.ShowInfo();
    }
}
