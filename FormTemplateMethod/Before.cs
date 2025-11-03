// Before.cs
using System;

public abstract class SiteBefore
{
    public abstract double GetBillAmount(double usage);
}

public class ResidentSiteBefore : SiteBefore
{
    public override double GetBillAmount(double usage)
    {
        double baseAmount = usage * 2000;
        double tax = baseAmount * 0.1;
        return baseAmount + tax;
    }
}

public class LifeLineSiteBefore : SiteBefore
{
    public override double GetBillAmount(double usage)
    {
        double baseAmount = usage * 1500;
        double tax = baseAmount * 0.05;
        return baseAmount + tax;
    }
}
