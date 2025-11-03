using System;

public class ClientBefore
{
    private DateTime previousEnd = new DateTime(2025, 10, 20);

    public void SendReport()
    {
        // ❌ Cần thao tác thêm ngày nhưng không thể mở rộng lớp DateTime gốc
        DateTime nextDay = previousEnd.AddDays(1);
        Console.WriteLine($"Next day: {nextDay.ToShortDateString()}");
    }
}
