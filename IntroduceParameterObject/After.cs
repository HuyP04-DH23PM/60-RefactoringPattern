// After.cs
using System;

public class DateRange
{
    public DateTime Start { get; }
    public DateTime End { get; }

    public DateRange(DateTime start, DateTime end)
    {
        Start = start;
        End = end;
    }

    public override string ToString()
    {
        return $"{Start:d} → {End:d}";
    }
}

public class CustomerAfter
{
    public double AmountInvoicedIn(DateRange range)
    {
        Console.WriteLine($"Calculating invoiced amount in range {range}");
        return 1200.0;
    }

    public double AmountReceivedIn(DateRange range)
    {
        Console.WriteLine($"Calculating received amount in range {range}");
        return 800.0;
    }

    public double AmountOverdueIn(DateRange range)
    {
        Console.WriteLine($"Calculating overdue amount in range {range}");
        return 400.0;
    }
}
