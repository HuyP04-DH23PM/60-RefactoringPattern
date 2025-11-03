using System;

class Program
{
    static void Main()
    {
        var deptBefore = new DepartmentBefore("Mr. Huy");
        var personBefore = new PersonBefore(deptBefore);
        var clientBefore = new ClientBefore();

        var deptAfter = new DepartmentAfter("Mr. Huy");
        var personAfter = new PersonAfter(deptAfter);
        var clientAfter = new ClientAfter();

        Console.WriteLine("=== Before Refactoring ===");
        clientBefore.PrintManager(personBefore);

        Console.WriteLine("=== After Refactoring ===");
        clientAfter.PrintManager(personAfter);
    }
}
