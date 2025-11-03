using System;
using System.Collections.Generic;

public class CustomerAfter
{
    public string Name { get; }
    private List<OrderAfter> orders = new List<OrderAfter>();

    public CustomerAfter(string name)
    {
        Name = name;
    }

    // ✅ Thêm liên kết ngược để biết các đơn hàng của mình
    public void AddOrder(OrderAfter order)
    {
        orders.Add(order);
    }

    public IEnumerable<OrderAfter> GetOrders()
    {
        return orders;
    }
}

public class OrderAfter
{
    private CustomerAfter customer;

    public OrderAfter(CustomerAfter customer)
    {
        this.customer = customer;
        // ✅ Thiết lập liên kết 2 chiều
        customer.AddOrder(this);
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order belongs to customer: {customer.Name}");
    }
}
