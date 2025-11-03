// After.cs
using System;

public class UnitAfter
{
    protected int health;

    public UnitAfter(int health)
    {
        this.health = health;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"[Unit] Health: {health}");
    }
}

public class SoldierAfter : UnitAfter
{
    public SoldierAfter(int health) : base(health) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Soldier] Health: {health} (no fuel needed)");
    }
}

public class TankAfter : UnitAfter
{
    private int fuel; // ✅ Chỉ Tank mới có fuel

    public TankAfter(int health, int fuel) : base(health)
    {
        this.fuel = fuel;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Tank] Health: {health}, Fuel: {fuel}");
    }
}
