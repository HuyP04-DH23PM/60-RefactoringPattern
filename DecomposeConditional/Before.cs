// Before.cs
using System;

public class EnergyCalculatorBefore
{
    private const int SUMMER_START = 6;  // tháng 6
    private const int SUMMER_END = 8;    // tháng 8

    private double winterRate = 0.12;
    private double winterServiceCharge = 5.0;
    private double summerRate = 0.10;

    public double CalculateCharge(int month, double quantity)
    {
        double charge;
        if (month < SUMMER_START || month > SUMMER_END)
        {
            charge = quantity * winterRate + winterServiceCharge;
        }
        else
        {
            charge = quantity * summerRate;
        }
        return charge;
    }
}
