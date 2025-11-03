// Before.cs
using System;
using System.Collections.Generic;

public class CustomerBefore
{
    private bool readyForSummaries;
    private List<double> invoices = new List<double>();

    public CustomerBefore()
    {
        invoices.AddRange(new[] { 100.0, 250.0, 50.0 });
    }

    // ❌ Phương thức này vừa trả giá trị (query) vừa thay đổi trạng thái (modifier)
    public double GetTotalOutstandingAndSetReadyForSummaries()
    {
        double total = 0;
        foreach (var invoice in invoices)
        {
            total += invoice;
        }

        readyForSummaries = true; // thay đổi trạng thái
        return total;
    }

    public bool IsReadyForSummaries() => readyForSummaries;
}
