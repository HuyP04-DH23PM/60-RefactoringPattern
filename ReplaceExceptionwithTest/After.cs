// After.cs
using System;

public class PeriodValuesAfter
{
    private double[] values;

    public PeriodValuesAfter(double[] values)
    {
        this.values = values;
    }

    // ✅ Dùng kiểm tra điều kiện thay vì bắt exception
    public double GetValueForPeriod(int periodNumber)
    {
        if (periodNumber < 0 || periodNumber >= values.Length)
        {
            return 0;
        }
        return values[periodNumber];
    }
}
