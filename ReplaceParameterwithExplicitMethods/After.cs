// After.cs
using System;

public class RectangleAfter
{
    private int height;
    private int width;

    // ✅ Tách thành các phương thức rõ ràng, không dùng parameter định danh
    public void SetHeight(int value)
    {
        height = value;
    }

    public void SetWidth(int value)
    {
        width = value;
    }

    public void Print()
    {
        Console.WriteLine($"Height: {height}, Width: {width}");
    }
}
