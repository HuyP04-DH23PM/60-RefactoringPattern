// After.cs
using System;

public class EmployeeAfter
{
    private int type;
    private string department;

    // ✅ Constructor đơn giản, ẩn khỏi bên ngoài
    private EmployeeAfter(int type, string department)
    {
        this.type = type;
        this.department = department;
    }

    // ✅ Factory Method xử lý logic tạo đối tượng
    public static EmployeeAfter Create(int type)
    {
        string department;
        switch (type)
        {
            case 1:
                department = "Engineering";
                break;
            case 2:
                department = "Sales";
                break;
            default:
                department = "General";
                break;
        }

        var employee = new EmployeeAfter(type, department);
        Console.WriteLine($"[After] Employee created via factory: type={type}, dept={department}");
        return employee;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Employee Type: {type}, Department: {department}");
    }
}
