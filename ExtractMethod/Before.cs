using System;

public class CustomerBefore
{
    private string name;
    private double outstanding;

    public CustomerBefore(string name, double outstanding)
    {
        this.name = name;
        this.outstanding = outstanding;
    }

    public void PrintOwing()
    {
        PrintBanner(); //Vừa gọi in banner vừa in ra màn hình.
        Console.WriteLine("name: " + name);
        Console.WriteLine("amount: " + GetOutstanding());
    }

    private void PrintBanner()
    {
        Console.WriteLine("**************************");
        Console.WriteLine("***** Customer Owes ******");
        Console.WriteLine("**************************");
    }

    private double GetOutstanding() => outstanding;
}
