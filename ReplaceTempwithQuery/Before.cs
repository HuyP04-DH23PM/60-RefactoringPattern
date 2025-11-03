using System;

// 🧩 REFRACTORING DEMO: Replace Temp with Query (Before)
// Mục tiêu: Đang dùng biến tạm `basePrice` để tính toán tổng tiền.
public class OrderBefore
{
    private int quantity;
    private double itemPrice;

    public OrderBefore(int quantity, double itemPrice)
    {
        this.quantity = quantity;
        this.itemPrice = itemPrice;
    }

    public double CalculateTotal()
    {
        double basePrice = quantity * itemPrice; // Biến tạm

        if (basePrice > 1000)
        {
            return basePrice * 0.95;
        }
        else
        {
            return basePrice * 0.98;
        }
    }
}
