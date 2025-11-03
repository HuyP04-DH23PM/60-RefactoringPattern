// After.cs
using System;

public class PersonAfter
{
    private string name;

    public PersonAfter(string name)
    {
        this.name = name;
    }

    public string GetName() => name;
    public void Introduce() => Console.WriteLine($"Hi, I’m {name}!");
}

public class EmployeeAfter : PersonAfter
{
    private string department;

    public EmployeeAfter(string name, string department)
        : base(name)
    {
        this.department = department;
    }

    public void ShowRole()
    {
        Console.WriteLine($"Employee: {GetName()} (Department: {department})");
    }
}
