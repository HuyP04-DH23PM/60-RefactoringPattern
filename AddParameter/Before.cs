// Before.cs
using System;

public class CustomerBefore
{
    public string Name { get; set; }

    public CustomerBefore(string name)
    {
        Name = name;
    }

    // ❌ Thiếu dữ liệu đầu vào, chỉ trả về contact mặc định
    public string GetContact()
    {
        return "Default contact: support@" + Name.ToLower() + ".com";
    }
}
