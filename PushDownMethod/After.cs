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
        Console.WriteLine($"[Soldier] Health: {health}");
    }
}

public class TankAfter : UnitAfter
{
    private int fuel;

    public TankAfter(int health, int fuel) : base(health)
    {
        this.fuel = fuel;
    }

    // ✅ Phương thức được "đẩy xuống" subclass
    public int GetFuel()
    {
        return fuel;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Tank] Health: {health}, Fuel: {fuel}");
    }
}
