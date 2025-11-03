// Before.cs
using System;

public class ProjectBefore
{
    public double GetMemberExpenseLimit()
    {
        return 1000; // giả lập
    }
}

public class EmployeeBefore
{
    private const double NULL_EXPENSE = -1;
    private double expenseLimit = NULL_EXPENSE;
    private ProjectBefore? primaryProject;

    public EmployeeBefore(ProjectBefore? project, double expenseLimit = NULL_EXPENSE)
    {
        this.primaryProject = project;
        this.expenseLimit = expenseLimit;
    }

    public double GetExpenseLimit()
    {
        // Giả định rằng phải có expenseLimit hoặc primaryProject
        return (expenseLimit != NULL_EXPENSE)
            ? expenseLimit
            : primaryProject.GetMemberExpenseLimit();
    }
}
