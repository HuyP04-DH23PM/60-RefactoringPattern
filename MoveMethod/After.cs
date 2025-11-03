using System;

public class AccountAfter
{
    public double InterestRate { get; set; } = 0.05;
}

public class BankAfter
{
    // ✅ Chuyển phương thức tính lãi qua class phù hợp (Bank)
    public double CalculateInterest(AccountAfter account, double balance)
    {
        return balance * account.InterestRate;
    }
}
