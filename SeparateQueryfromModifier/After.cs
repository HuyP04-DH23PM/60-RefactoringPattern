// After.cs
using System;
using System.Collections.Generic;

public class CustomerAfter
{
    private bool readyForSummaries;
    private List<double> invoices = new List<double>();

    public CustomerAfter()
    {
        invoices.AddRange(new[] { 100.0, 250.0, 50.0 });
    }

    // ✅ Query: chỉ trả về kết quả, không thay đổi trạng thái
    public double GetTotalOutstanding()
    {
        double total = 0;
        foreach (var invoice in invoices)
        {
            total += invoice;
        }
        return total;
    }

    // ✅ Modifier: chỉ thay đổi trạng thái
    public void SetReadyForSummaries()
    {
        readyForSummaries = true;
    }

    public bool IsReadyForSummaries() => readyForSummaries;
}
