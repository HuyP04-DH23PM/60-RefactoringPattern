using System;

public class IntervalWindowBefore
{
    private string start;
    private string end;
    private string length;

    // ❌ GUI class đang chứa luôn logic tính toán domain → vi phạm nguyên tắc tách biệt trách nhiệm
    public void OnStartFieldChanged(string value)
    {
        start = value;
        CalculateLength();
    }

    public void OnEndFieldChanged(string value)
    {
        end = value;
        CalculateLength();
    }

    private void CalculateLength()
    {
        if (DateTime.TryParse(start, out var s) && DateTime.TryParse(end, out var e))
        {
            var diff = (e - s).TotalDays;
            length = diff.ToString();
            Console.WriteLine($"[UI] Length updated: {length}");
        }
    }
}
