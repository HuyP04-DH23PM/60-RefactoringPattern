using System;
using System.Collections.Generic;

// 🧩 Trước Refactoring: Hai lớp liên kết 2 chiều (Order ↔ Customer)
public class CustomerBefore
{
    public string Name { get; }
    private List<OrderBefore> orders = new List<OrderBefore>();

    public CustomerBefore(string name)
    {
        Name = name;
    }

    public void AddOrder(OrderBefore order)
    {
        orders.Add(order);
    }

    public IEnumerable<OrderBefore> GetOrders()
    {
        return orders;
    }
}

public class OrderBefore
{
    private CustomerBefore customer;

    public OrderBefore(CustomerBefore customer)
    {
        this.customer = customer;
        customer.AddOrder(this); // Liên kết ngược
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order belongs to customer: {customer.Name}");
    }
}
