using System;

// ✅ Dùng class để mô tả rõ ý nghĩa của từng phần tử
public class Performance
{
    public string Name { get; private set; }
    public int Wins { get; private set; }

    public void SetName(string name)
    {
        Name = name;
    }

    public void SetWins(string wins)
    {
        Wins = int.Parse(wins);
    }

    public void Print()
    {
        Console.WriteLine($"{Name} won {Wins} matches.");
    }
}

public class PerformanceAfter
{
    public void PrintPerformance()
    {
        Performance row = new Performance();
        row.SetName("Liverpool");
        row.SetWins("15");
        row.Print();
    }
}
