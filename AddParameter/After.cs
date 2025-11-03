// After.cs
using System;

public class CustomerAfter
{
    public string Name { get; set; }

    public CustomerAfter(string name)
    {
        Name = name;
    }

    // ✅ Thêm parameter "date" để đủ dữ liệu quyết định
    public string GetContact(DateTime date)
    {
        if (date.Hour >= 9 && date.Hour < 17)
        {
            return "Business contact: support@" + Name.ToLower() + ".com";
        }
        else
        {
            return "After-hours contact: help@" + Name.ToLower() + ".com";
        }
    }
}
