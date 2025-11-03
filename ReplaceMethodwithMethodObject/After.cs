using System;

// 🧩 REFRACTORING DEMO: Replace Method with Method Object (After)
// Mục tiêu: Tách logic phức tạp trong Price() ra thành class riêng PriceCalculator.
public class OrderAfter
{
    private double itemPrice;
    private int quantity;
    private double discountRate;

    public OrderAfter(double itemPrice, int quantity, double discountRate)
    {
        this.itemPrice = itemPrice;
        this.quantity = quantity;
        this.discountRate = discountRate;
    }

    // ✅ Bây giờ chỉ còn một dòng gọi đến class mới
    public double Price()
    {
        return new PriceCalculator(this).Compute();
    }

    // Các getter (để PriceCalculator truy cập)
    public double GetItemPrice() => itemPrice;
    public int GetQuantity() => quantity;
    public double GetDiscountRate() => discountRate;
}

// ✅ Class mới chứa toàn bộ logic phức tạp được tách ra
public class PriceCalculator
{
    private readonly double itemPrice;
    private readonly int quantity;
    private readonly double discountRate;

    public PriceCalculator(OrderAfter order)
    {
        this.itemPrice = order.GetItemPrice();
        this.quantity = order.GetQuantity();
        this.discountRate = order.GetDiscountRate();
    }

    public double Compute()
    {
        double primaryBasePrice = itemPrice * quantity;
        double secondaryBasePrice = primaryBasePrice * discountRate;
        double tertiaryBasePrice = (primaryBasePrice - secondaryBasePrice) * 1.1;

        return tertiaryBasePrice;
    }
}
