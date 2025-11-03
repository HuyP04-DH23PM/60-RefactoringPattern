using System;

public class PhysicsAfter
{
    // ✅ Đặt hằng số có tên rõ ràng để diễn tả ý nghĩa
    private const double GRAVITATIONAL_CONSTANT = 9.81;

    public double PotentialEnergy(double mass, double height)
    {
        return mass * height * GRAVITATIONAL_CONSTANT;
    }
}
