// Before.cs
using System;

public class JobItemBefore
{
    private int unitPrice;
    private int quantity;
    private EmployeeBefore employee; // ❌ Chỉ áp dụng cho job dạng nhân công

    public JobItemBefore(int unitPrice, int quantity)
    {
        this.unitPrice = unitPrice;
        this.quantity = quantity;
    }

    public JobItemBefore(EmployeeBefore employee, int quantity)
    {
        this.employee = employee;
        this.quantity = quantity;
    }

    public int GetTotalPrice()
    {
        // Nếu là job nhân công thì lấy lương từ employee
        if (employee != null)
        {
            return quantity * employee.GetRate();
        }
        return quantity * unitPrice;
    }

    public int GetUnitPrice()
    {
        return (employee != null) ? employee.GetRate() : unitPrice;
    }

    public EmployeeBefore GetEmployee()
    {
        return employee;
    }
}

public class EmployeeBefore
{
    private string name;
    private int rate;

    public EmployeeBefore(string name, int rate)
    {
        this.name = name;
        this.rate = rate;
    }

    public int GetRate() => rate;
    public string GetName() => name;
}
