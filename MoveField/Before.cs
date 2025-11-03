using System;

public class CustomerBefore
{
    // ❌ Field đặt sai chỗ: thuộc tính DiscountRate này thực ra dùng bởi Account nhiều hơn
    public double DiscountRate = 0.1;
}

public class AccountBefore
{
    private CustomerBefore customer;

    public AccountBefore(CustomerBefore customer)
    {
        this.customer = customer;
    }

    public double GetDiscount(double price)
    {
        // Account đang dùng DiscountRate của Customer
        return price * customer.DiscountRate;
    }
}
