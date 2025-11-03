// Before.cs
using System;

public class PersonBefore
{
    private string name;

    public PersonBefore(string name)
    {
        this.name = name;
    }

    public string GetName() => name;
    public void Introduce() => Console.WriteLine($"Hi, I’m {name}!");
}

public class EmployeeBefore
{
    private PersonBefore person;

    public EmployeeBefore(PersonBefore person)
    {
        this.person = person;
    }

    // Delegate lại toàn bộ các phương thức của Person
    public string GetName() => person.GetName();
    public void Introduce() => person.Introduce();

    public void ShowRole()
    {
        Console.WriteLine($"Employee: {GetName()}");
    }
}
