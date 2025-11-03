// After.cs
using System;

public class EmployeeAfter
{
    private bool isDead;
    private bool isSeparated;
    private bool isRetired;

    public EmployeeAfter(bool isDead, bool isSeparated, bool isRetired)
    {
        this.isDead = isDead;
        this.isSeparated = isSeparated;
        this.isRetired = isRetired;
    }

    public double GetPayAmount()
    {
        if (isDead)
            return DeadAmount();

        if (isSeparated)
            return SeparatedAmount();

        if (isRetired)
            return RetiredAmount();

        return NormalPayAmount();
    }

    private double DeadAmount() => 0;
    private double SeparatedAmount() => 500;
    private double RetiredAmount() => 1000;
    private double NormalPayAmount() => 2000;
}
