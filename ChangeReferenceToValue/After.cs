using System;

public class CurrencyAfter
{
    public string Code { get; }

    public CurrencyAfter(string code)
    {
        Code = code;
    }

    // ✅ So sánh theo giá trị chứ không phải tham chiếu
    public override bool Equals(object obj)
    {
        if (obj is not CurrencyAfter other) return false;
        return Code == other.Code;
    }

    public override int GetHashCode() => Code.GetHashCode();
}

public class CustomerAfter
{
    private string name;
    private CurrencyAfter currency;

    public CustomerAfter(string name, string currencyCode)
    {
        this.name = name;
        this.currency = new CurrencyAfter(currencyCode);
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Customer: {name}, Currency: {currency.Code}");
    }
}
