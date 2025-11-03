using System;
using System.Collections.Generic;

public class CustomerBefore
{
    public string Name { get; }

    public CustomerBefore(string name)
    {
        Name = name;
    }
}

public class OrderBefore
{
    private CustomerBefore customer;

    public OrderBefore(string customerName)
    {
        // ❌ Mỗi đơn hàng tạo một đối tượng Customer riêng — trùng lặp dữ liệu
        customer = new CustomerBefore(customerName);
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order for customer: {customer.Name}");
    }
}
