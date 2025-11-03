using System;

public class DepartmentAfter
{
    public string Manager { get; set; }

    public DepartmentAfter(string manager)
    {
        Manager = manager;
    }
}

public class PersonAfter
{
    public DepartmentAfter Department { get; }

    public PersonAfter(DepartmentAfter department)
    {
        Department = department;
    }
}

public class ClientAfter
{
    public void PrintManager(PersonAfter person)
    {
        // ✅ Bỏ lớp trung gian: gọi trực tiếp Department.Manager
        Console.WriteLine(person.Department.Manager);
    }
}
