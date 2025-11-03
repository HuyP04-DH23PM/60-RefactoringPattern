// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var daysTempRangeBefore = new TempRangeBefore(15, 25);
        var planBefore = new HeatingPlanBefore(10, 30);

        int low = daysTempRangeBefore.GetLow();
        int high = daysTempRangeBefore.GetHigh();
        bool withinBefore = planBefore.WithinRange(low, high);
        Console.WriteLine($"Within plan (before): {withinBefore}");

        Console.WriteLine("\n=== After Refactoring ===");
        var daysTempRangeAfter = new TempRangeAfter(15, 25);
        var planAfter = new HeatingPlanAfter(10, 30);

        bool withinAfter = planAfter.WithinRange(daysTempRangeAfter);
        Console.WriteLine($"Within plan (after): {withinAfter}");
    }
}
