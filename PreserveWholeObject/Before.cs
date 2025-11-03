// Before.cs
using System;

public class TempRangeBefore
{
    private int low;
    private int high;

    public TempRangeBefore(int low, int high)
    {
        this.low = low;
        this.high = high;
    }

    public int GetLow() => low;
    public int GetHigh() => high;
}

public class HeatingPlanBefore
{
    private int minTemp;
    private int maxTemp;

    public HeatingPlanBefore(int min, int max)
    {
        minTemp = min;
        maxTemp = max;
    }

    // ❌ Nhận từng giá trị riêng lẻ
    public bool WithinRange(int low, int high)
    {
        return low >= minTemp && high <= maxTemp;
    }
}
