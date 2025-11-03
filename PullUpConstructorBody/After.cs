// After.cs
using System;

public class EmployeeAfter
{
    protected string name;
    protected string id;

    // ✅ Constructor chung
    public EmployeeAfter(string name, string id)
    {
        this.name = name;
        this.id = id;
    }
}

public class ManagerAfter : EmployeeAfter
{
    private int grade;

    // ✅ Gọi constructor cha, chỉ xử lý phần riêng
    public ManagerAfter(string name, string id, int grade)
        : base(name, id)
    {
        this.grade = grade;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"[Manager] Name: {name}, ID: {id}, Grade: {grade}");
    }
}

public class EngineerAfter : EmployeeAfter
{
    private string level;

    // ✅ Cũng gọi constructor cha
    public EngineerAfter(string name, string id, string level)
        : base(name, id)
    {
        this.level = level;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"[Engineer] Name: {name}, ID: {id}, Level: {level}");
    }
}
