// After.cs
using System;

public abstract class BirdAfter
{
    public abstract double GetSpeed();

    protected double GetBaseSpeed() => 10.0;
    protected double GetLoadFactor() => 3.0;
}

// 🐦 European Bird
public class European : BirdAfter
{
    public override double GetSpeed()
    {
        return GetBaseSpeed();
    }
}

// 🦜 African Bird
public class African : BirdAfter
{
    public override double GetSpeed()
    {
        return GetBaseSpeed() - GetLoadFactor();
    }
}

// 🐤 Norwegian Blue Bird
public class NorwegianBlue : BirdAfter
{
    private bool isNailed;
    public NorwegianBlue(bool isNailed)
    {
        this.isNailed = isNailed;
    }

    public override double GetSpeed()
    {
        return isNailed ? 0 : GetBaseSpeed();
    }
}
