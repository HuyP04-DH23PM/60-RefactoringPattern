using System;

public class PersonBefore
{
    // ❌ Dùng "type code" (số int) để biểu diễn nhóm máu
    // 0 = O, 1 = A, 2 = B, 3 = AB
    private int bloodGroup;

    public static readonly int O = 0;
    public static readonly int A = 1;
    public static readonly int B = 2;
    public static readonly int AB = 3;

    public PersonBefore(int bloodGroup)
    {
        this.bloodGroup = bloodGroup;
    }

    public int GetBloodGroup()
    {
        return bloodGroup;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Person blood group code: {bloodGroup}");
    }
}
