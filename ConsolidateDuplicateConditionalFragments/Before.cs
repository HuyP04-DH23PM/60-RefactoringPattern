// Before.cs
public class OrderProcessorBefore
{
    private double price = 100;
    private double total;

    public void ProcessOrder()
    {
        if (IsSpecialDeal())
        {
            total = price * 0.95;
            Send();
        }
        else
        {
            total = price * 0.98;
            Send();
        }
    }

    private bool IsSpecialDeal()
    {
        return true; // giả lập
    }

    private void Send()
    {
        Console.WriteLine($"Total: {total}");
    }
}
