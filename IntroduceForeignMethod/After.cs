using System;

public class ReportAfter
{
    private DateTime previousEnd = new DateTime(2025, 10, 20);

    public void SendReport()
    {
        // ✅ Gọi phương thức "ngoại" để tách logic riêng
        DateTime nextDay = NextDay(previousEnd);
        Console.WriteLine($"Next day: {nextDay.ToShortDateString()}");
    }

    // ✅ "Foreign Method" — thêm hàm tạm thời cho lớp ngoài (DateTime)
    private static DateTime NextDay(DateTime date)
    {
        return date.AddDays(1);
    }
}
