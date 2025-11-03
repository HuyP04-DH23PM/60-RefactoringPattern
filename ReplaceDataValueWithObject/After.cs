using System;

public class Customer
{
    public string Name { get; set; }

    public Customer(string name)
    {
        Name = name;
    }

    // ✅ Bây giờ có thể mở rộng hành vi riêng cho Customer
    public void Greet()
    {
        Console.WriteLine($"Welcome, {Name}!");
    }
}

public class OrderAfter
{
    private Customer customer;

    public OrderAfter(Customer customer)
    {
        this.customer = customer;
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order for customer: {customer.Name}");
        customer.Greet();
    }
}
