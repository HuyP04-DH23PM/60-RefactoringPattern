using System;

// 🧠 Refactoring: Extract Method
public class CustomerAfter
{
    private string name;
    private double outstanding;

    public CustomerAfter(string name, double outstanding)
    {
        this.name = name;
        this.outstanding = outstanding;
    }

    public void PrintOwing()
    {
        PrintBanner();
        PrintDetails();
    }

    private void PrintBanner()
    {
        Console.WriteLine("**************************");
        Console.WriteLine("***** Customer Owes ******");
        Console.WriteLine("**************************");
    }

    private void PrintDetails()
    {
        Console.WriteLine("name: " + name);
        Console.WriteLine("amount: " + GetOutstanding());
    }

    private double GetOutstanding() => outstanding;
}