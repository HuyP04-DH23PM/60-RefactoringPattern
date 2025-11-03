// After.cs
using System;

public abstract class SiteAfter
{
    // Template Method
    public double GetBillAmount(double usage)
    {
        double baseAmount = GetBaseAmount(usage);
        double tax = baseAmount * GetTaxRate();
        return baseAmount + tax;
    }

    // Các bước chi tiết sẽ được định nghĩa lại trong subclass
    protected abstract double GetBaseAmount(double usage);
    protected abstract double GetTaxRate();
}

// ---------------- Subclasses ----------------

public class ResidentSiteAfter : SiteAfter
{
    protected override double GetBaseAmount(double usage) => usage * 2000;
    protected override double GetTaxRate() => 0.1;
}

public class LifeLineSiteAfter : SiteAfter
{
    protected override double GetBaseAmount(double usage) => usage * 1500;
    protected override double GetTaxRate() => 0.05;
}
