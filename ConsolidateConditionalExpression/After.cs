// After.cs
public class DisabilityCalculatorAfter
{
    public double DisabilityAmount()
    {
        if (IsNotEligibleForDisability())
        {
            return 0;
        }

        // Compute the disability amount.
        double amount = 1000; // Example calculation
        return amount;
    }

    private bool IsNotEligibleForDisability()
    {
        return seniority < 2 || monthsDisabled > 12 || isPartTime;
    }

    // Mock data (chỉ để demo)
    private int seniority = 1;
    private int monthsDisabled = 10;
    private bool isPartTime = false;
}
