// Before.cs
using System;

public class UnitBefore
{
    protected int health;
    protected int fuel; // ❌ Không phải tất cả Unit đều có fuel

    public UnitBefore(int health, int fuel)
    {
        this.health = health;
        this.fuel = fuel;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"[Unit] Health: {health}, Fuel: {fuel}");
    }
}

public class SoldierBefore : UnitBefore
{
    public SoldierBefore(int health) : base(health, 0) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Soldier] Health: {health} (doesn't use fuel)");
    }
}

public class TankBefore : UnitBefore
{
    public TankBefore(int health, int fuel) : base(health, fuel) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Tank] Health: {health}, Fuel: {fuel}");
    }
}
