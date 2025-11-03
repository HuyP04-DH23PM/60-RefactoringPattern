// After.cs
using System;

public class UnitAfter
{
    protected int health;

    public UnitAfter(int health)
    {
        this.health = health;
    }

    public virtual void ShowStatus()
    {
        Console.WriteLine($"[Unit] Health: {health}");
    }
}

public class SoldierAfter : UnitAfter
{
    public SoldierAfter(int health) : base(health) { }

    public override void ShowStatus()
    {
        Console.WriteLine($"[Soldier] Health: {health}");
    }
}

public class TankAfter : UnitAfter
{
    public TankAfter(int health) : base(health) { }

    public override void ShowStatus()
    {
        Console.WriteLine($"[Tank] Health: {health}");
    }
}
