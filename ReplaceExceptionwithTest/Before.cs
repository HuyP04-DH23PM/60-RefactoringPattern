// Before.cs
using System;

public class PeriodValuesBefore
{
    private double[] values;

    public PeriodValuesBefore(double[] values)
    {
        this.values = values;
    }

    // ❌ Dùng try-catch cho trường hợp có thể kiểm tra được bằng điều kiện
    public double GetValueForPeriod(int periodNumber)
    {
        try
        {
            return values[periodNumber];
        }
        catch (IndexOutOfRangeException)
        {
            return 0;
        }
    }
}
