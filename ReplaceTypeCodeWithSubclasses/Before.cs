using System;

// ❌ Trước khi Refactor: dùng type code để phân biệt loại nhân viên
public class Employee_Before
{
    public const int ENGINEER = 0;
    public const int SALESMAN = 1;

    private int _type;
    public string Name { get; }

    public Employee_Before(string name, int type)
    {
        Name = name;
        _type = type;
    }

    // Hành vi bị điều khiển bằng "type code"
    public double GetPayRate()
    {
        if (_type == ENGINEER)
            return 5000;
        else if (_type == SALESMAN)
            return 4000;
        else
            throw new Exception("Invalid employee type");
    }

    public override string ToString()
    {
        return $"{Name} - Type: {_type}, Pay Rate: {GetPayRate()}";
    }
}
