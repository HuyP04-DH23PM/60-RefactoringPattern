// After.cs
using System;

public class EmployeeAfter
{
    private string name;
    private double baseSalary;
    private string role; // ✅ thêm thay vì tạo subclass vô nghĩa

    public EmployeeAfter(string name, double baseSalary, string role)
    {
        this.name = name;
        this.baseSalary = baseSalary;
        this.role = role;
    }

    public double GetSalary() => baseSalary;
    public string GetName() => name;
    public string GetRole() => role;

    public void ShowInfo()
    {
        Console.WriteLine($"[Employee] {name} - Role: {role}, Salary: {baseSalary}");
    }
}
