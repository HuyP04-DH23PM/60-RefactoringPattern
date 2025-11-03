// Before.cs
using System;

public class OrderBefore
{
    private int quantity;
    private double itemPrice;

    public OrderBefore(int quantity, double itemPrice)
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

    // ❌ Nhận giá trị từ bên ngoài thay vì tự gọi trực tiếp
    public double DiscountedPrice(double basePrice, double seasonDiscount, double fees)
    {
        return basePrice - (basePrice * seasonDiscount) + fees;
    }

    public double GetFinalPrice()
    {
        int basePrice = quantity * (int)itemPrice;
        double seasonDiscount = this.GetSeasonDiscount();
        double fees = this.GetFees();

        // Gọi hàm DiscountedPrice() với tham số là kết quả query
        return DiscountedPrice(basePrice, seasonDiscount, fees);
    }
}
