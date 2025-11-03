using System;

public class DiscountBefore
{
    public int Discount(int inputVal, int quantity)
    {
        if (quantity > 50)
        {
            inputVal -= 2; // ❌ Gán lại giá trị cho tham số
        }

        return inputVal;
    }
}
