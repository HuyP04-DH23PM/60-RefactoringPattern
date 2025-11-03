// After.cs
using System;

public class EmployeeAfter
{
    public string Name { get; set; }

    public EmployeeAfter(string name)
    {
        Name = name;
    }

    // ✅ Chuyển sang private vì chỉ dùng trong class
    private void AMethod()
    {
        Console.WriteLine($"{Name}: Running internal logic...");
    }

    public void Work()
    {
        AMethod();
        Console.WriteLine($"{Name} is working...");
    }
}
