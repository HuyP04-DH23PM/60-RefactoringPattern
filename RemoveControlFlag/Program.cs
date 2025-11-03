// Program.cs
using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 3, 8, 15, 23, 42 };

        Console.WriteLine("=== Before Refactoring ===");
        var before = new ControlFlagExampleBefore();
        before.FindValue(numbers, 15);
        before.FindValue(numbers, 99);

        Console.WriteLine("\n=== After Refactoring ===");
        var after = new ControlFlagExampleAfter();
        after.FindValue(numbers, 15);
        after.FindValue(numbers, 99);
    }
}
