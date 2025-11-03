// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var stackBefore = new StackBefore();
        stackBefore.Push(10);
        stackBefore.Push(20);
        Console.WriteLine($"Popped: {stackBefore.Pop()}");
        Console.WriteLine($"Is Empty: {stackBefore.IsStackEmpty()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var stackAfter = new StackAfter();
        stackAfter.Push(10);
        stackAfter.Push(20);
        Console.WriteLine($"Popped: {stackAfter.Pop()}");
        Console.WriteLine($"Is Empty: {stackAfter.IsEmpty()}");
    }
}
