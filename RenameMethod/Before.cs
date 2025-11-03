// Before.cs
using System;

public class CustomerBefore
{
    private string firstName;
    private string secondName;

    public CustomerBefore(string firstName, string secondName)
    {
        this.firstName = firstName;
        this.secondName = secondName;
    }

    // ❌ Tên phương thức mơ hồ, không rõ ràng
    public string GetSnm()
    {
        return secondName;
    }
}
