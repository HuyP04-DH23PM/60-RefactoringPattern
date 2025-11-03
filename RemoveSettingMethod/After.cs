// After.cs
using System;

public class CustomerAfter
{
    public string Name { get; }
    public int ImmutableValue { get; }

    public CustomerAfter(string name, int value)
    {
        Name = name;
        ImmutableValue = value;
    }

    // ✅ Không có phương thức setter nào cả
}
