using System;

public class PerformanceBefore
{
    public void PrintPerformance()
    {
        // ❌ Dữ liệu bị lưu trong mảng → không rõ nghĩa, dễ sai index
        string[] row = new string[2];
        row[0] = "Liverpool";
        row[1] = "15";

        Console.WriteLine($"{row[0]} won {row[1]} matches.");
    }
}
