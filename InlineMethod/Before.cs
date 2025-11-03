using System;

// 🧩 REFRACTORING: Inline Method (Before)
// Có một hàm phụ chỉ làm đúng 1 việc đơn giản → không cần thiết.
public class PizzaDeliveryBefore
{
    private int numberOfLateDeliveries;

    public PizzaDeliveryBefore(int numberOfLateDeliveries)
    {
        this.numberOfLateDeliveries = numberOfLateDeliveries;
    }

    public int GetRating()
    {
        return MoreThanFiveLateDeliveries() ? 2 : 1;
    }

    private bool MoreThanFiveLateDeliveries()
    {
        return numberOfLateDeliveries > 5;
    }
}
