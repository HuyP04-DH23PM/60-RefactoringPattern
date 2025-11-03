using System;
using System.Collections.Generic;

public class CustomerAfter
{
    public string Name { get; }

    private static readonly Dictionary<string, CustomerAfter> _instances = new();

    // ✅ Dùng phương thức Factory để đảm bảo mỗi tên Customer chỉ có 1 instance duy nhất
    private CustomerAfter(string name)
    {
        Name = name;
    }

    public static CustomerAfter GetCustomer(string name)
    {
        if (!_instances.ContainsKey(name))
        {
            _instances[name] = new CustomerAfter(name);
        }

        return _instances[name];
    }
}

public class OrderAfter
{
    private CustomerAfter customer;

    public OrderAfter(string customerName)
    {
        // ✅ Lấy Customer tham chiếu từ “cache” thay vì tạo mới
        customer = CustomerAfter.GetCustomer(customerName);
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Order for customer: {customer.Name}");
    }
}
