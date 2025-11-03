using System;

public class Order_After
{
    public double BasePrice() => 1200;
}

public class DiscountAfter
{
    public bool HasDiscount(Order_After order)
    {
        // ✅ Dùng trực tiếp biểu thức thay cho biến tạm
        return order.BasePrice() > 1000;
    }
}
