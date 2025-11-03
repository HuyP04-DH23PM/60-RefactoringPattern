// After.cs
using System;

public class OrderAfter
{
    private int quantity;
    private double itemPrice;

    public OrderAfter(int quantity, double itemPrice)
    {
        this.quantity = quantity;
        this.itemPrice = itemPrice;
    }

    public double GetSeasonDiscount()
    {
        return 0.1; // 10% seasonal discount
    }

    public double GetFees()
    {
        return 5.0; // flat shipping fee
    }

    // ✅ Không cần truyền discount và fees, tự gọi trực tiếp
    public double DiscountedPrice(double basePrice)
    {
        return basePrice - (basePrice * GetSeasonDiscount()) + GetFees();
    }

    public double GetFinalPrice()
    {
        int basePrice = quantity * (int)itemPrice;
        return DiscountedPrice(basePrice);
    }
}
