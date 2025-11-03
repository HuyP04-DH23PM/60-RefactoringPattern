using System;

public class ReportBefore
{
    private DateTime previousEnd = new DateTime(2025, 10, 20);

    public void SendReport()
    {
        // ❌ Thêm 1 ngày vào previousEnd trực tiếp trong phương thức
        DateTime nextDay = previousEnd.AddDays(1);
        Console.WriteLine($"Next day: {nextDay.ToShortDateString()}");
    }
}
