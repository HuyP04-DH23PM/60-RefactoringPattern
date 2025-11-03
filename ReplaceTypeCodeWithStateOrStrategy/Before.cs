using System;

// ❌ Trước khi refactor: Class Employee chứa "type code" điều khiển hành vi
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
