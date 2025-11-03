using System;

public class Order_Before
{
    public double BasePrice() => 1200;
}

public class DiscountBefore
{
    public bool HasDiscount(Order_Before order)
    {
        double basePrice = order.BasePrice(); // ❌ Biến tạm không cần thiết
        return basePrice > 1000;
    }
}
