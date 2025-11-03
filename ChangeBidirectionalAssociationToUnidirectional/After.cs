using System;

// ✅ Sau Refactoring: Giữ lại liên kết cần thiết (Order → Customer)
// Loại bỏ liên kết ngược không dùng đến

public class CustomerAfter
{
    public string Name { get; }

    public CustomerAfter(string name)
    {
        Name = name;
    }
}

public class OrderAfter
{
    private CustomerAfter customer;

    public OrderAfter(CustomerAfter customer)
    {
        this.customer = customer;
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order belongs to customer: {customer.Name}");
    }
}
