// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var soldierBefore = new SoldierBefore(80);
        var tankBefore = new TankBefore(200);
        soldierBefore.ShowStatus();
        tankBefore.ShowStatus();

        Console.WriteLine("\n=== After Refactoring ===");
        UnitAfter soldierAfter = new SoldierAfter(80);
        UnitAfter tankAfter = new TankAfter(200);
        soldierAfter.ShowStatus();
        tankAfter.ShowStatus();
    }
}
