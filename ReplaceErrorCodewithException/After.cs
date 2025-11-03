// After.cs
using System;

// ✅ Custom Exception để mô tả lỗi rõ ràng hơn
public class BalanceException : Exception
{
    public BalanceException() : base("Insufficient balance to perform this operation.") { }
}

public class AccountAfter
{
    private int _balance;

    public AccountAfter(int balance)
    {
        _balance = balance;
    }

    // ✅ Ném exception thay vì trả mã lỗi
    public void Withdraw(int amount)
    {
        if (amount > _balance)
        {
            throw new BalanceException();
        }

        _balance -= amount;
    }

    public int GetBalance() => _balance;
}
