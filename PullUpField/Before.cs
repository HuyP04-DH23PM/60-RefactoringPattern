// Before.cs
using System;

public class SoldierBefore
{
    public int health;

    public SoldierBefore(int health)
    {
        this.health = health;
    }

    public void ShowStatus()
    {
        Console.WriteLine($"[Soldier] Health: {health}");
    }
}

public class TankBefore
{
    public int health;

    public TankBefore(int health)
    {
        this.health = health;
    }

    public void ShowStatus()
    {
        Console.WriteLine($"[Tank] Health: {health}");
    }
}
