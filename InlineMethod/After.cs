using System;

// 🧩 REFRACTORING: Inline Method (After)
// Đưa nội dung của hàm phụ vào trực tiếp, loại bỏ hàm không cần thiết.
public class PizzaDeliveryAfter
{
    private int numberOfLateDeliveries;

    public PizzaDeliveryAfter(int numberOfLateDeliveries)
    {
        this.numberOfLateDeliveries = numberOfLateDeliveries;
    }

    public int GetRating()
    {
        return numberOfLateDeliveries > 5 ? 2 : 1;
    }
}
