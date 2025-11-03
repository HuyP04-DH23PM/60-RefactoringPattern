// Before.cs
using System;

public class EmployeeBefore
{
    public string Name { get; set; }
    public double Salary { get; private set; }

    public EmployeeBefore(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }

    // ❌ Hai hàm khác nhau chỉ vì khác tỉ lệ phần trăm
    public void FivePercentRaise()
    {
        Salary += Salary * 0.05;
    }

    public void TenPercentRaise()
    {
        Salary += Salary * 0.10;
    }
}
