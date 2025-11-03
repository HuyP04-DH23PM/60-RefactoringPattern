using System;

public class PersonAfter
{
    // ✅ Field được đóng gói — không cho truy cập trực tiếp
    private string name;

    // ✅ Dùng property để kiểm soát việc get/set
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
}
