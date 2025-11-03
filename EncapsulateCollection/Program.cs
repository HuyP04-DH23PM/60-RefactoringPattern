using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        var personBefore = new PersonBefore();
        personBefore.Courses.Add(new Course_Before("Math"));
        personBefore.Courses.Add(new Course_Before("Physics"));
        personBefore.Courses.RemoveAt(0); // ❌ Có thể sửa trực tiếp
        Console.WriteLine($"Courses count: {personBefore.Courses.Count}");

        Console.WriteLine("\n=== After Refactoring ===");
        var personAfter = new PersonAfter();
        personAfter.AddCourse(new Course_After("Math"));
        personAfter.AddCourse(new Course_After("Physics"));
        personAfter.RemoveCourse(new Course_After("Math")); // Không lỗi, có kiểm soát
        personAfter.PrintCourses();
    }
}
