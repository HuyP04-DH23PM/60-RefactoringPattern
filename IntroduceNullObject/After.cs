// After.cs
using System;

public class BillingPlanAfter
{
    public static BillingPlanAfter Basic() => new BillingPlanAfter("Basic Plan");
    public string Name { get; }
    public BillingPlanAfter(string name) => Name = name;
}

public abstract class CustomerAfter
{
    public abstract bool IsNull { get; }
    public abstract BillingPlanAfter GetPlan();
}

public class RealCustomer : CustomerAfter
{
    public override bool IsNull => false;

    public override BillingPlanAfter GetPlan() => new BillingPlanAfter("Standard Plan");
}

public sealed class NullCustomer : CustomerAfter
{
    public override bool IsNull => true;

    public override BillingPlanAfter GetPlan() => BillingPlanAfter.Basic();
}

public class OrderAfter
{
    public CustomerAfter? Customer { get; set; }
}

public class NullObjectExampleAfter
{
    public void ProcessOrder(OrderAfter order)
    {
        // Nếu Customer null → dùng NullCustomer thay thế
        var customer = order.Customer ?? new NullCustomer();
        var plan = customer.GetPlan();

        Console.WriteLine($"Assigned plan: {plan.Name}");
    }
}
