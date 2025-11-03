// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var b1 = new BirdBefore("EUROPEAN");
        var b2 = new BirdBefore("AFRICAN");
        var b3 = new BirdBefore("NORWEGIAN_BLUE", isNailed: true);

        Console.WriteLine($"European speed: {b1.GetSpeed()}");
        Console.WriteLine($"African speed: {b2.GetSpeed()}");
        Console.WriteLine($"NorwegianBlue speed (nailed): {b3.GetSpeed()}");

        Console.WriteLine("\n=== After Refactoring ===");
        BirdAfter bird1 = new European();
        BirdAfter bird2 = new African();
        BirdAfter bird3 = new NorwegianBlue(true);

        Console.WriteLine($"European speed: {bird1.GetSpeed()}");
        Console.WriteLine($"African speed: {bird2.GetSpeed()}");
        Console.WriteLine($"NorwegianBlue speed (nailed): {bird3.GetSpeed()}");
    }
}
