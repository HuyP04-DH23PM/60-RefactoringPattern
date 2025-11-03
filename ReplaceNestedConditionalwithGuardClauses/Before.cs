// Before.cs
using System;

public class EmployeeBefore
{
    private bool isDead;
    private bool isSeparated;
    private bool isRetired;

    public EmployeeBefore(bool isDead, bool isSeparated, bool isRetired)
    {
        this.isDead = isDead;
        this.isSeparated = isSeparated;
        this.isRetired = isRetired;
    }

    public double GetPayAmount()
    {
        double result;

        if (isDead)
        {
            result = DeadAmount();
        }
        else
        {
            if (isSeparated)
            {
                result = SeparatedAmount();
            }
            else
            {
                if (isRetired)
                {
                    result = RetiredAmount();
                }
                else
                {
                    result = NormalPayAmount();
                }
            }
        }

        return result;
    }

    private double DeadAmount() => 0;
    private double SeparatedAmount() => 500;
    private double RetiredAmount() => 1000;
    private double NormalPayAmount() => 2000;
}
