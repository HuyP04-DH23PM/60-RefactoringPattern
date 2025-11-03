// After.cs
using System;

public class CustomerAfter
{
    private string firstName;
    private string secondName;

    public CustomerAfter(string firstName, string secondName)
    {
        this.firstName = firstName;
        this.secondName = secondName;
    }

    // ✅ Tên rõ ràng, dễ hiểu
    public string GetSecondName()
    {
        return secondName;
    }
}
