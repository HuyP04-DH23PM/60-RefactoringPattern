using System;

// 🧩 REFRACTORING DEMO: Replace Temp with Query (After)
// Mục tiêu: Loại bỏ biến tạm `basePrice` và thay bằng lời gọi hàm BasePrice().
public class OrderAfter
{
    private int quantity;
    private double itemPrice;

    public OrderAfter(int quantity, double itemPrice)
    {
        this.quantity = quantity;
        this.itemPrice = itemPrice;
    }

    public double CalculateTotal()
    {
        if (BasePrice() > 1000)
        {
            return BasePrice() * 0.95;
        }
        else
        {
            return BasePrice() * 0.98;
        }
    }

    // ✅ Đưa logic tính basePrice vào hàm riêng
    private double BasePrice()
    {
        return quantity * itemPrice;
    }
}
