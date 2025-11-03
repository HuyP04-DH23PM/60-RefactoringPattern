using System;

public class RangeBefore
{
    private int low, high;

    public RangeBefore(int low, int high)
    {
        this.low = low;
        this.high = high;
    }

    public bool Includes(int arg)
    {
        return arg >= low && arg <= high; // ❌ Truy cập trực tiếp vào field
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Range: {low} - {high}");
    }
}
