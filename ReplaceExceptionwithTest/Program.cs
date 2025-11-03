// Program.cs
using System;

class Program
{
    static void Main()
    {
        double[] arr = { 10.5, 20.0, 30.5 };
        int validIndex = 1;
        int invalidIndex = 5;

        Console.WriteLine("=== Before Refactoring ===");
        var before = new PeriodValuesBefore(arr);
        Console.WriteLine($"Valid Index ({validIndex}): {before.GetValueForPeriod(validIndex)}");
        Console.WriteLine($"Invalid Index ({invalidIndex}): {before.GetValueForPeriod(invalidIndex)}");

        Console.WriteLine("\n=== After Refactoring ===");
        var after = new PeriodValuesAfter(arr);
        Console.WriteLine($"Valid Index ({validIndex}): {after.GetValueForPeriod(validIndex)}");
        Console.WriteLine($"Invalid Index ({invalidIndex}): {after.GetValueForPeriod(invalidIndex)}");
    }
}
