// Before.cs
using System;

public class CustomerBefore
{
    public string Name { get; private set; }
    private int immutableValue;

    public CustomerBefore(string name, int value)
    {
        Name = name;
        immutableValue = value;
    }

    // ❌ Cho phép thay đổi giá trị vốn phải bất biến
    public void SetImmutableValue(int newValue)
    {
        immutableValue = newValue;
    }

    public int GetImmutableValue()
    {
        return immutableValue;
    }
}
