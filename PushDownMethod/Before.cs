// Before.cs
using System;

public class UnitBefore
{
    protected int health;
    protected int fuel = 0; // Không phải Unit nào cũng có fuel

    public UnitBefore(int health)
    {
        this.health = health;
    }

    // ❌ Phương thức chỉ áp dụng cho Tank, không cho Soldier
    public int GetFuel()
    {
        return fuel;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"[Unit] Health: {health}");
    }
}

public class SoldierBefore : UnitBefore
{
    public SoldierBefore(int health) : base(health) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Soldier] Health: {health}");
    }
}

public class TankBefore : UnitBefore
{
    public TankBefore(int health, int fuel) : base(health)
    {
        this.fuel = fuel;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Tank] Health: {health}, Fuel: {fuel}");
    }
}
