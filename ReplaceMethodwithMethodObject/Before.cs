using System;

// 🧩 REFRACTORING DEMO: Replace Method with Method Object (Before)
// Mục tiêu: Hàm Price() trong Order quá dài, chứa nhiều biến tạm và logic phức tạp.
public class OrderBefore
{
    private double itemPrice;
    private int quantity;
    private double discountRate;

    public OrderBefore(double itemPrice, int quantity, double discountRate)
    {
        this.itemPrice = itemPrice;
        this.quantity = quantity;
        this.discountRate = discountRate;
    }

    public double Price()
    {
        double primaryBasePrice = itemPrice * quantity;
        double secondaryBasePrice = primaryBasePrice * discountRate;
        double tertiaryBasePrice = (primaryBasePrice - secondaryBasePrice) * 1.1;

        // Giả lập tính toán phức tạp
        return tertiaryBasePrice;
    }
}
