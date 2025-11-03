// Before.cs
using System;

public class EmployeeBefore
{
    public string Name { get; set; }

    public EmployeeBefore(string name)
    {
        Name = name;
    }

    // ❌ Public nhưng chỉ được dùng nội bộ
    public void AMethod()
    {
        Console.WriteLine($"{Name}: Running internal logic...");
    }

    public void Work()
    {
        AMethod();
        Console.WriteLine($"{Name} is working...");
    }
}
