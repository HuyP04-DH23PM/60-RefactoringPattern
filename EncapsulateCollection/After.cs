using System;
using System.Collections.Generic;

public class Course_After
{
    public string Name { get; }

    public Course_After(string name)
    {
        Name = name;
    }
}

public class PersonAfter
{
    private readonly List<Course_After> _courses = new List<Course_After>();

    // ✅ Chỉ cho phép đọc danh sách, không cho sửa trực tiếp từ bên ngoài
    public IReadOnlyList<Course_After> Courses => _courses.AsReadOnly();

    // ✅ Cung cấp phương thức kiểm soát thêm / xóa phần tử
    public void AddCourse(Course_After course)
    {
        if (!_courses.Contains(course))
            _courses.Add(course);
    }

    public void RemoveCourse(Course_After course)
    {
        _courses.Remove(course);
    }

    public void PrintCourses()
    {
        Console.WriteLine("Courses:");
        foreach (var c in _courses)
            Console.WriteLine($"- {c.Name}");
    }
}
