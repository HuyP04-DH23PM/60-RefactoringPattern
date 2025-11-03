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
    private DepartmentAfter department;

    public PersonAfter(DepartmentAfter department)
    {
        this.department = department;
    }

    // ✅ Ẩn delegate: cung cấp phương thức trực tiếp để truy cập Manager
    public string GetManager()
    {
        return department.Manager;
    }
}

public class ClientAfter
{
    public void PrintManager(PersonAfter person)
    {
        // ✅ Client chỉ cần gọi trực tiếp
        Console.WriteLine(person.GetManager());
    }
}
