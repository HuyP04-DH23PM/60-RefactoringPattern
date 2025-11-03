// After.cs
using System;

public class EnergyCalculatorAfter
{
    private const int SUMMER_START = 6;
    private const int SUMMER_END = 8;

    private double winterRate = 0.12;
    private double winterServiceCharge = 5.0;
    private double summerRate = 0.10;

    public double CalculateCharge(int month, double quantity)
    {
        double charge;
        if (IsSummer(month))
        {
            charge = SummerCharge(quantity);
        }
        else
        {
            charge = WinterCharge(quantity);
        }
        return charge;
    }

    private bool IsSummer(int month)
    {
        return month >= SUMMER_START && month <= SUMMER_END;
    }

    private double SummerCharge(double quantity)
    {
        return quantity * summerRate;
    }

    private double WinterCharge(double quantity)
    {
        return quantity * winterRate + winterServiceCharge;
    }
}
