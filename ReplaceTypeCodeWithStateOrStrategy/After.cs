using System;

// ✅ Sau khi refactor: dùng "composition" + Strategy pattern
public class Employee_After
{
    private readonly IEmployeeType _type;
    public string Name { get; }

    public Employee_After(string name, IEmployeeType type)
    {
        Name = name;
        _type = type;
    }

    public double GetPayRate() => _type.GetPayRate();

    public override string ToString()
    {
        return $"{Name} - Type: {_type.GetType().Name}, Pay Rate: {GetPayRate()}";
    }
}

// 🧩 Strategy Interface
public interface IEmployeeType
{
    double GetPayRate();
}

// 🧩 Concrete Strategies
public class EngineerType : IEmployeeType
{
    public double GetPayRate() => 5000;
}

public class SalesmanType : IEmployeeType
{
    public double GetPayRate() => 4000;
}
