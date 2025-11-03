// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var soldierBefore = new SoldierBefore(80);
        var tankBefore = new TankBefore(200, 100);
        soldierBefore.ShowInfo();
        tankBefore.ShowInfo();

        Console.WriteLine("\n=== After Refactoring ===");
        var soldierAfter = new SoldierAfter(80);
        var tankAfter = new TankAfter(200, 100);
        soldierAfter.ShowInfo();
        tankAfter.ShowInfo();
    }
}
