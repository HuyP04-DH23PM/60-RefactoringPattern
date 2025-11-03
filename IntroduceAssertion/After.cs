// After.cs
using System;
using System.Diagnostics;

public class ProjectAfter
{
    public double GetMemberExpenseLimit()
    {
        return 1000;
    }
}

public class EmployeeAfter
{
    private const double NULL_EXPENSE = -1;
    private double expenseLimit = NULL_EXPENSE;
    private ProjectAfter? primaryProject;

    public EmployeeAfter(ProjectAfter? project, double expenseLimit = NULL_EXPENSE)
    {
        this.primaryProject = project;
        this.expenseLimit = expenseLimit;
    }

    public double GetExpenseLimit()
    {
        // 🧠 Assertion: Một trong hai phải tồn tại
        Debug.Assert(expenseLimit != NULL_EXPENSE || primaryProject != null,
            "Either expenseLimit or primaryProject must be defined.");

        return (expenseLimit != NULL_EXPENSE)
            ? expenseLimit
            : primaryProject!.GetMemberExpenseLimit();
    }
}
