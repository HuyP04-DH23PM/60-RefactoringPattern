using System;

public class DiscountAfter
{
    public int Discount(int inputVal, int quantity)
    {
        int result = inputVal; // ✅ Sao chép sang biến cục bộ

        if (quantity > 50)
        {
            result -= 2; // Gán cho biến riêng, không đụng vào parameter
        }

        return result;
    }
}
