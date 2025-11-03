// Before.cs
using System;
using System.Diagnostics;

public class RectangleBefore
{
    private int height;
    private int width;

    // ❌ Một phương thức điều hướng hành vi bằng parameter "name"
    public void SetValue(string name, int value)
    {
        if (name.Equals("height", StringComparison.OrdinalIgnoreCase))
        {
            height = value;
            return;
        }

        if (name.Equals("width", StringComparison.OrdinalIgnoreCase))
        {
            width = value;
            return;
        }

        Debug.Fail("Invalid property name");
    }

    public void Print()
    {
        Console.WriteLine($"Height: {height}, Width: {width}");
    }
}
