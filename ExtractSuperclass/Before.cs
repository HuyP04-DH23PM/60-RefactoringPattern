// Before.cs
using System;

public class EmployeeBefore
{
    private string name;
    private int annualCost;
    private string id;

    public EmployeeBefore(string name, int annualCost, string id)
    {
        this.name = name;
        this.annualCost = annualCost;
        this.id = id;
    }

    public string GetName() => name;
    public int GetAnnualCost() => annualCost;
    public string GetId() => id;
}

public class DepartmentBefore
{
    private string name;
    private int totalAnnualCost;
    private int headCount;

    public DepartmentBefore(string name, int totalAnnualCost, int headCount)
    {
        this.name = name;
        this.totalAnnualCost = totalAnnualCost;
        this.headCount = headCount;
    }

    public string GetName() => name;
    public int GetTotalAnnualCost() => totalAnnualCost;
    public int GetHeadCount() => headCount;
}
