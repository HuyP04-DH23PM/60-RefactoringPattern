using System;
using System.Collections.Generic;

public class Course_Before
{
    public string Name { get; }

    public Course_Before(string name)
    {
        Name = name;
    }
}

public class PersonBefore
{
    // ❌ Danh sách được public thông qua getter/setter — có thể bị thay đổi trực tiếp
    public List<Course_Before> Courses { get; set; } = new List<Course_Before>();
}
