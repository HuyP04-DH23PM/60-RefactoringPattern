// Before.cs
public class DisabilityCalculatorBefore
{
    public double DisabilityAmount()
    {
        if (seniority < 2)
        {
            return 0;
        }
        if (monthsDisabled > 12)
        {
            return 0;
        }
        if (isPartTime)
        {
            return 0;
        }

        // Compute the disability amount.
        double amount = 1000; // Example calculation
        return amount;
    }

    // Mock data (chỉ để demo)
    private int seniority = 1;
    private int monthsDisabled = 10;
    private bool isPartTime = false;
}
