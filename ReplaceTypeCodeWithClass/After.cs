using System;

public class BloodGroup
{
    private int code;
    private BloodGroup(int code)
    {
        this.code = code;
    }

    // ✅ Dùng static instance thay vì mã số
    public static readonly BloodGroup O = new BloodGroup(0);
    public static readonly BloodGroup A = new BloodGroup(1);
    public static readonly BloodGroup B = new BloodGroup(2);
    public static readonly BloodGroup AB = new BloodGroup(3);

    public int GetCode()
    {
        return code;
    }

    public override string ToString()
    {
        return code switch
        {
            0 => "O",
            1 => "A",
            2 => "B",
            3 => "AB",
            _ => "Unknown"
        };
    }
}

public class PersonAfter
{
    private BloodGroup bloodGroup;

    public PersonAfter(BloodGroup bloodGroup)
    {
        this.bloodGroup = bloodGroup;
    }

    public BloodGroup GetBloodGroup()
    {
        return bloodGroup;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Person blood group: {bloodGroup}");
    }
}
