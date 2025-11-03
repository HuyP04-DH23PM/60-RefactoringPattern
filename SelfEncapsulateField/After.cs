using System;

public class RangeAfter
{
    private int low, high;

    public RangeAfter(int low, int high)
    {
        this.low = low;
        this.high = high;
    }

    // ✅ Đóng gói field bằng getter/setter
    public int Low
    {
        get { return low; }
        set { low = value; }
    }

    public int High
    {
        get { return high; }
        set { high = value; }
    }

    public bool Includes(int arg)
    {
        // ✅ Truy cập qua property, giúp dễ thay đổi logic sau này
        return arg >= Low && arg <= High;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Range: {Low} - {High}");
    }
}
