// After.cs
using System;

public class EmployeeAfter
{
    public string Name { get; set; }
    public double Salary { get; private set; }

    public EmployeeAfter(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }

    // ✅ Một hàm duy nhất, có tham số linh hoạt
    public void Raise(double percentage)
    {
        Salary += Salary * (percentage / 100.0);
    }
}
