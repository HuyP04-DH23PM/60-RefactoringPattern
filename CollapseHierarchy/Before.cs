// Before.cs
using System;

public class EmployeeBefore
{
    protected string name;
    protected double baseSalary;

    public EmployeeBefore(string name, double baseSalary)
    {
        this.name = name;
        this.baseSalary = baseSalary;
    }

    public virtual double GetSalary() => baseSalary;
    public string GetName() => name;

    public void ShowInfo()
    {
        Console.WriteLine($"[Employee] {name} - Salary: {baseSalary}");
    }
}

public class SalesmanBefore : EmployeeBefore
{
    public SalesmanBefore(string name, double baseSalary)
        : base(name, baseSalary)
    {
    }

    // Không có thêm hành vi riêng
}
