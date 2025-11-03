using System;

class Program
{
    static void Main()
    {
        var before = new PersonBefore(PersonBefore.A);
        var after = new PersonAfter(BloodGroup.A);

        Console.WriteLine("=== Before Refactoring ===");
        before.PrintInfo();

        Console.WriteLine("=== After Refactoring ===");
        after.PrintInfo();
    }
}
