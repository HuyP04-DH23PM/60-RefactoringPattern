// After.cs
using System;

public abstract class PartyAfter
{
    protected string name;

    public PartyAfter(string name)
    {
        this.name = name;
    }

    public string GetName() => name;

    // ✅ Hành vi chung được trừu tượng hóa
    public abstract int GetAnnualCost();
}

public class EmployeeAfter : PartyAfter
{
    private int annualCost;
    private string id;

    public EmployeeAfter(string name, int annualCost, string id)
        : base(name)
    {
        this.annualCost = annualCost;
        this.id = id;
    }

    public string GetId() => id;

    public override int GetAnnualCost() => annualCost;
}

public class DepartmentAfter : PartyAfter
{
    private int totalAnnualCost;
    private int headCount;

    public DepartmentAfter(string name, int totalAnnualCost, int headCount)
        : base(name)
    {
        this.totalAnnualCost = totalAnnualCost;
        this.headCount = headCount;
    }

    public int GetHeadCount() => headCount;

    public override int GetAnnualCost() => totalAnnualCost;
}
