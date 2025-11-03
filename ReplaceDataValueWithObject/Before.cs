using System;

public class OrderBefore
{
    private string customer; // ❌ Customer chỉ là 1 chuỗi, không thể mở rộng hành vi

    public OrderBefore(string customer)
    {
        this.customer = customer;
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order for customer: {customer}");
    }
}
