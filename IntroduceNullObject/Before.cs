// Before.cs
using System;

public class BillingPlan
{
    public static BillingPlan Basic() => new BillingPlan("Basic Plan");
    public string Name { get; }
    public BillingPlan(string name) => Name = name;
}

public class CustomerBefore
{
    public virtual BillingPlan GetPlan() => new BillingPlan("Standard Plan");
}

public class OrderBefore
{
    public CustomerBefore? Customer { get; set; }
}

public class NullObjectExampleBefore
{
    public void ProcessOrder(OrderBefore order)
    {
        BillingPlan plan;

        if (order.Customer == null)
        {
            plan = BillingPlan.Basic();
        }
        else
        {
            plan = order.Customer.GetPlan();
        }

        Console.WriteLine($"Assigned plan: {plan.Name}");
    }
}
