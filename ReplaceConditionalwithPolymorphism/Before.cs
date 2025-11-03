// Before.cs
using System;

public class BirdBefore
{
    private string type;
    private bool isNailed;

    public BirdBefore(string type, bool isNailed = false)
    {
        this.type = type;
        this.isNailed = isNailed;
    }

    public double GetSpeed()
    {
        switch (type)
        {
            case "EUROPEAN":
                return GetBaseSpeed();

            case "AFRICAN":
                return GetBaseSpeed() - GetLoadFactor();

            case "NORWEGIAN_BLUE":
                return isNailed ? 0 : GetBaseSpeed();

            default:
                throw new Exception("Unknown bird type");
        }
    }

    private double GetBaseSpeed() => 10.0;
    private double GetLoadFactor() => 3.0;
}
