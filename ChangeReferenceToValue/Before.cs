using System;

public class CurrencyBefore
{
    public string Code { get; }

    public CurrencyBefore(string code)
    {
        Code = code;
    }
}

public class CustomerBefore
{
    private string name;
    private CurrencyBefore currency;

    public CustomerBefore(string name, CurrencyBefore currency)
    {
        this.name = name;
        this.currency = currency;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Customer: {name}, Currency: {currency.Code}");
    }
}
