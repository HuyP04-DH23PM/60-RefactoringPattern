using System;

class Program
{
    static void Main()
    {
        var physicsBefore = new PhysicsBefore();
        var physicsAfter = new PhysicsAfter();

        double mass = 10;     // kg
        double height = 5;    // m

        Console.WriteLine("=== Before Refactoring ===");
        Console.WriteLine($"Potential Energy: {physicsBefore.PotentialEnergy(mass, height)}");

        Console.WriteLine("\n=== After Refactoring ===");
        Console.WriteLine($"Potential Energy: {physicsAfter.PotentialEnergy(mass, height)}");
    }
}
