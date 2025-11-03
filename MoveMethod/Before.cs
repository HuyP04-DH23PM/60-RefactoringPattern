using System;

public class AccountBefore
{
    public double InterestRate { get; set; } = 0.05;

    // ❌ Phương thức tính lãi suất đặt sai chỗ (nằm trong Account)
    public double CalculateInterest(double balance)
    {
        return balance * InterestRate;
    }
}

public class BankBefore
{
    public double GetInterest(AccountBefore account, double balance)
    {
        return account.CalculateInterest(balance);
    }
}
