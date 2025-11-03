using System;

// ✅ Domain class tách riêng logic nghiệp vụ
public class Interval
{
    public string Start { get; set; }
    public string End { get; set; }
    public string Length { get; private set; }

    public void CalculateLength()
    {
        if (DateTime.TryParse(Start, out var s) && DateTime.TryParse(End, out var e))
        {
            var diff = (e - s).TotalDays;
            Length = diff.ToString();
        }
    }
}

// ✅ GUI chỉ còn nhiệm vụ quan sát và cập nhật dữ liệu
public class IntervalWindowAfter
{
    private Interval interval = new Interval();

    public void OnStartFieldChanged(string value)
    {
        interval.Start = value;
        interval.CalculateLength();
        Display();
    }

    public void OnEndFieldChanged(string value)
    {
        interval.End = value;
        interval.CalculateLength();
        Display();
    }

    private void Display()
    {
        Console.WriteLine($"[UI] Length updated: {interval.Length}");
    }
}
