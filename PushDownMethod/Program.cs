// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var soldierBefore = new SoldierBefore(100);
        var tankBefore = new TankBefore(200, 80);
        soldierBefore.ShowInfo();
        tankBefore.ShowInfo();
        Console.WriteLine($"Tank Fuel (Before): {tankBefore.GetFuel()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var soldierAfter = new SoldierAfter(100);
        var tankAfter = new TankAfter(200, 80);
        soldierAfter.ShowInfo();
        tankAfter.ShowInfo();
        Console.WriteLine($"Tank Fuel (After): {tankAfter.GetFuel()}");
    }
}
