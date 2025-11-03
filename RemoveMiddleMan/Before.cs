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

    // ❌ Người trung gian: Person chỉ chuyển tiếp lời gọi
    public string GetManager()
    {
        return department.Manager;
    }
}

public class ClientBefore
{
    public void PrintManager(PersonBefore person)
    {
        // Client phụ thuộc vào Person để lấy Manager
        Console.WriteLine(person.GetManager());
    }
}
