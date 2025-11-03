using System;

class Program
{
    static void Main()
    {
        string[] people = { "Bob", "Kent", "Lisa" };

        var before = new PersonFinderBefore();
        var after = new PersonFinderAfter();

        Console.WriteLine("=== Before Refactoring ===");
        Console.WriteLine(before.FoundPerson(people));

        Console.WriteLine("=== After Refactoring ===");
        Console.WriteLine(after.FoundPerson(people));
    }
}
