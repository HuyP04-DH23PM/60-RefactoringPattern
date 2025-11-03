// Before.cs
using System;

public class EmployeeBefore
{
    private int type;
    private string department;

    // ❌ Constructor làm quá nhiều việc
    public EmployeeBefore(int type)
    {
        this.type = type;

        if (type == 1)
            department = "Engineering";
        else if (type == 2)
            department = "Sales";
        else
            department = "General";

        Console.WriteLine($"[Before] New Employee created of type {type} in {department} department.");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Employee Type: {type}, Department: {department}");
    }
}
