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

    public OrderBefore(CustomerBefore customer)
    {
        // ❌ Quan hệ 1 chiều: chỉ Order biết Customer
        this.customer = customer;
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order belongs to customer: {customer.Name}");
    }
}
