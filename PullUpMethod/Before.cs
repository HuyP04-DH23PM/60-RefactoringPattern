// Before.cs
using System;

public class SoldierBefore
{
    private int health;

    public SoldierBefore(int health)
    {
        this.health = health;
    }

    // ❌ Phương thức trùng với TankBefore
    public int GetHealth()
    {
        return health;
    }
}

public class TankBefore
{
    private int health;

    public TankBefore(int health)
    {
        this.health = health;
    }

    // ❌ Phương thức giống hệt SoldierBefore
    public int GetHealth()
    {
        return health;
    }
}
