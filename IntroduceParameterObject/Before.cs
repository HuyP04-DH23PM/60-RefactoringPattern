// Before.cs
using System;

public class CustomerBefore
{
    // ❌ Nhiều hàm lặp lại cùng nhóm tham số (start, end)
    public double AmountInvoicedIn(DateTime start, DateTime end)
    {
        Console.WriteLine($"Calculating invoiced amount from {start:d} to {end:d}");
        return 1200.0;
    }

    public double AmountReceivedIn(DateTime start, DateTime end)
    {
        Console.WriteLine($"Calculating received amount from {start:d} to {end:d}");
        return 800.0;
    }

    public double AmountOverdueIn(DateTime start, DateTime end)
    {
        Console.WriteLine($"Calculating overdue amount from {start:d} to {end:d}");
        return 400.0;
    }
}
