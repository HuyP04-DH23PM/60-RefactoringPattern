using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        Person_Before p1 = new Male();
        Person_Before p2 = new Female();
        Console.WriteLine($"Male code: {p1.GetCode()}");
        Console.WriteLine($"Female code: {p2.GetCode()}");

        Console.WriteLine("\n=== After Refactoring ===");
        var person1 = new Person_After("John", 'M');
        var person2 = new Person_After("Alice", 'F');
        Console.WriteLine(person1);
        Console.WriteLine(person2);
    }
}
