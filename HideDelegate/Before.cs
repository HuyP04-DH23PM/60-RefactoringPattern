using System;

public class DepartmentBefore
{
    public string Manager { get; set; }

    public DepartmentBefore(string manager)
    {
        Manager = manager;
    }
}

public class PersonBefore
{
    private DepartmentBefore department;

    public PersonBefore(DepartmentBefore department)
    {
        this.department = department;
    }

    public DepartmentBefore GetDepartment()
    {
        return department;
    }
}

public class ClientBefore
{
    public void PrintManager(PersonBefore person)
    {
        // ❌ Client phải gọi qua nhiều lớp trung gian (Person → Department)
        Console.WriteLine(person.GetDepartment().Manager);
    }
}
