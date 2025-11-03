// After.cs
using System;

public class JobItemAfter
{
    protected int unitPrice;
    protected int quantity;

    public JobItemAfter(int unitPrice, int quantity)
    {
        this.unitPrice = unitPrice;
        this.quantity = quantity;
    }

    public virtual int GetUnitPrice() => unitPrice;
    public int GetQuantity() => quantity;
    public virtual int GetTotalPrice() => GetUnitPrice() * GetQuantity();
}

public class LaborItemAfter : JobItemAfter
{
    private EmployeeAfter employee;

    public LaborItemAfter(EmployeeAfter employee, int quantity)
        : base(employee.GetRate(), quantity)
    {
        this.employee = employee;
    }

    public EmployeeAfter GetEmployee() => employee;

    // ✅ Override lại UnitPrice (theo lương nhân công)
    public override int GetUnitPrice() => employee.GetRate();
}

public class EmployeeAfter
{
    private string name;
    private int rate;

    public EmployeeAfter(string name, int rate)
    {
        this.name = name;
        this.rate = rate;
    }

    public int GetRate() => rate;
    public string GetName() => name;
}
