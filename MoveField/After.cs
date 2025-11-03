using System;

public class CustomerAfter
{
    private AccountAfter account;

    public CustomerAfter(AccountAfter account)
    {
        this.account = account;
    }

    public double GetDiscount(double price)
    {
        // ✅ Giờ DiscountRate nằm đúng chỗ — trong Account
        return price * account.DiscountRate;
    }
}

public class AccountAfter
{
    public double DiscountRate = 0.1;
}
