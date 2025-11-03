// After.cs
using System;

public class ControlFlagExampleAfter
{
    public void FindValue(int[] numbers, int target)
    {
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == target)
            {
                Console.WriteLine($"Found target {target} at index {i}");
                return; // Dừng ngay thay vì dùng cờ
            }
        }

        Console.WriteLine("Target not found.");
    }
}
