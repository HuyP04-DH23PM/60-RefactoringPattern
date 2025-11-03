using System;

// ✅ Sau khi Refactor: dùng kế thừa (subclass) thay vì type code
public abstract class Employee_After
{
    public string Name { get; }

    protected Employee_After(string name)
    {
        Name = name;
    }

    // Cho phép mỗi subclass định nghĩa riêng hành vi
    public abstract double GetPayRate();

    public override string ToString()
    {
        return $"{Name} - Pay Rate: {GetPayRate()}";
    }
}

public class Engineer : Employee_After
{
    public Engineer(string name) : base(name) { }

    public override double GetPayRate() => 5000;
}

public class Salesman : Employee_After
{
    public Salesman(string name) : base(name) { }

    public override double GetPayRate() => 4000;
}
