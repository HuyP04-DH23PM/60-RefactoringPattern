// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var rectBefore = new RectangleBefore();
        rectBefore.SetValue("height", 20);
        rectBefore.SetValue("width", 40);
        rectBefore.Print();

        Console.WriteLine("\n=== After Refactoring ===");
        var rectAfter = new RectangleAfter();
        rectAfter.SetHeight(20);
        rectAfter.SetWidth(40);
        rectAfter.Print();
    }
}
