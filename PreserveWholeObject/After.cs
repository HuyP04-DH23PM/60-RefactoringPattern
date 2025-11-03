// After.cs
using System;

public class TempRangeAfter
{
    private int low;
    private int high;

    public TempRangeAfter(int low, int high)
    {
        this.low = low;
        this.high = high;
    }

    public int GetLow() => low;
    public int GetHigh() => high;
}

public class HeatingPlanAfter
{
    private int minTemp;
    private int maxTemp;

    public HeatingPlanAfter(int min, int max)
    {
        minTemp = min;
        maxTemp = max;
    }

    // ✅ Nhận toàn bộ object thay vì nhiều giá trị riêng lẻ
    public bool WithinRange(TempRangeAfter range)
    {
        return range.GetLow() >= minTemp && range.GetHigh() <= maxTemp;
    }
}
