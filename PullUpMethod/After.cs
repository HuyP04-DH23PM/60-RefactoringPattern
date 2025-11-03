// After.cs
using System;

public abstract class UnitAfter
{
    protected int health;

    public UnitAfter(int health)
    {
        this.health = health;
    }

    // ✅ Phương thức chung được “kéo lên” lớp cha
    public int GetHealth()
    {
        return health;
    }
}

public class SoldierAfter : UnitAfter
{
    public SoldierAfter(int health) : base(health) { }
}

public class TankAfter : UnitAfter
{
    public TankAfter(int health) : base(health) { }
}
