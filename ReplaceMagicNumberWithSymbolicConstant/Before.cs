using System;

public class PhysicsBefore
{
    // ❌ Số 9.81 là “magic number” — không rõ ý nghĩa, khó bảo trì
    public double PotentialEnergy(double mass, double height)
    {
        return mass * height * 9.81;
    }
}
