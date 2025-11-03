// Before.cs
using System;

public class ControlFlagExampleBefore
{
    public void FindValue(int[] numbers, int target)
    {
        bool found = false;

        for (int i = 0; i < numbers.Length && !found; i++)
        {
            if (numbers[i] == target)
            {
                Console.WriteLine($"Found target {target} at index {i}");
                found = true; // Dùng cờ để thoát
            }
        }

        if (!found)
        {
            Console.WriteLine("Target not found.");
        }
    }
}
