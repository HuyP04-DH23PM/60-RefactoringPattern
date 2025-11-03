// Before.cs
using System;

public class EmployeeBefore
{
    private string name;
    private string department;
    private int rate;
    private bool specialSkill;

    public EmployeeBefore(string name, string department, int rate, bool specialSkill)
    {
        this.name = name;
        this.department = department;
        this.rate = rate;
        this.specialSkill = specialSkill;
    }

    public string GetName() => name;
    public string GetDepartment() => department;
    public int GetRate() => rate;
    public bool HasSpecialSkill() => specialSkill;

    public void ShowInfo()
    {
        Console.WriteLine($"[Employee] {name} - Dept: {department}, Rate: {rate}, Special: {specialSkill}");
    }
}
