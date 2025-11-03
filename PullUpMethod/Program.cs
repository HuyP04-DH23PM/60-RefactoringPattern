// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var soldierBefore = new SoldierBefore(80);
        var tankBefore = new TankBefore(200);
        Console.WriteLine($"Soldier health: {soldierBefore.GetHealth()}");
        Console.WriteLine($"Tank health: {tankBefore.GetHealth()}");

        Console.WriteLine("\n=== After Refactoring ===");
        UnitAfter soldierAfter = new SoldierAfter(80);
        UnitAfter tankAfter = new TankAfter(200);
        Console.WriteLine($"Soldier health: {soldierAfter.GetHealth()}");
        Console.WriteLine($"Tank health: {tankAfter.GetHealth()}");
    }
}
