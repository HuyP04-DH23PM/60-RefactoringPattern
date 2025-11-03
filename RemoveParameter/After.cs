// After.cs
using System;

public class CustomerAfter
{
    public string Name { get; set; }

    public CustomerAfter(string name)
    {
        Name = name;
    }

    // ✅ Xóa parameter 'date' vì không sử dụng
    public string GetContact()
    {
        return $"Contact: support@{Name.ToLower()}.com";
    }
}
