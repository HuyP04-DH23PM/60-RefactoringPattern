// After.cs
using System;

public interface IBillableAfter
{
    int GetRate();
    bool HasSpecialSkill();
}

public class EmployeeAfter : IBillableAfter
{
    private string name;
    private string department;
    private int rate;
    private bool specialSkill;

    public EmployeeAfter(string name, string department, int rate, bool specialSkill)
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

public class FreelancerAfter : IBillableAfter
{
    private string name;
    private int hourlyRate;
    private bool certified;

    public FreelancerAfter(string name, int hourlyRate, bool certified)
    {
        this.name = name;
        this.hourlyRate = hourlyRate;
        this.certified = certified;
    }

    public int GetRate() => hourlyRate;
    public bool HasSpecialSkill() => certified;

    public void ShowInfo()
    {
        Console.WriteLine($"[Freelancer] {name} - Rate: {hourlyRate}, Certified: {certified}");
    }
}
