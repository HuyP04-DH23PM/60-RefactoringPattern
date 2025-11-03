using System;

public class MfDate
{
    private DateTime date;

    public MfDate(int year, int month, int day)
    {
        date = new DateTime(year, month, day);
    }

    // ✅ Mở rộng hành vi bằng wrapper method
    public DateTime NextDay()
    {
        return date.AddDays(1);
    }

    // ✅ Có thể thêm các phương thức tiện ích khác
    public DateTime ToDateTime()
    {
        return date;
    }

    public override string ToString()
    {
        return date.ToShortDateString();
    }
}

public class ClientAfter
{
    private MfDate previousEnd = new MfDate(2025, 10, 20);

    public void SendReport()
    {
        DateTime nextDay = previousEnd.NextDay();
        Console.WriteLine($"Next day: {nextDay.ToShortDateString()}");
    }
}
