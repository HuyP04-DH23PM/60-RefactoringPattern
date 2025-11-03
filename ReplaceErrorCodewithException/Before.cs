// Before.cs
using System;

public class AccountBefore
{
    private int _balance;

    public AccountBefore(int balance)
    {
        _balance = balance;
    }

    // ❌ Trả về mã lỗi thay vì ném Exception
    public int Withdraw(int amount)
    {
        if (amount > _balance)
        {
            return -1; // lỗi: không đủ tiền
        }

        _balance -= amount;
        return 0; // thành công
    }

    public int GetBalance() => _balance;
}
