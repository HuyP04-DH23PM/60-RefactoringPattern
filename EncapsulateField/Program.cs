using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var personBefore = new PersonBefore();
        personBefore.name = "Huy"; // Truy cập trực tiếp field
        Console.WriteLine(personBefore.name);

        Console.WriteLine("\n=== After Refactoring ===");
        var personAfter = new PersonAfter();
        personAfter.Name = "Huy";  // ✅ Truy cập qua property
        Console.WriteLine(personAfter.Name);
    }
}
