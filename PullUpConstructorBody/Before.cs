// Before.cs
using System;

public class ManagerBefore
{
    private string name;
    private string id;
    private int grade;

    // ❌ Constructor chứa mã trùng lặp (name, id)
    public ManagerBefore(string name, string id, int grade)
    {
        this.name = name;
        this.id = id;
        this.grade = grade;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"[Manager] Name: {name}, ID: {id}, Grade: {grade}");
    }
}

public class EngineerBefore
{
    private string name;
    private string id;
    private string level;

    // ❌ Cũng lặp lại name, id giống Manager
    public EngineerBefore(string name, string id, string level)
    {
        this.name = name;
        this.id = id;
        this.level = level;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"[Engineer] Name: {name}, ID: {id}, Level: {level}");
    }
}
