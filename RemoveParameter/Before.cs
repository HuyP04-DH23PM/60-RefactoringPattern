// Before.cs
using System;

public class CustomerBefore
{
    public string Name { get; set; }

    public CustomerBefore(string name)
    {
        Name = name;
    }

    // ❌ Tham số 'date' không được dùng
    public string GetContact(DateTime date)
    {
        return $"Contact: support@{Name.ToLower()}.com";
    }
}
