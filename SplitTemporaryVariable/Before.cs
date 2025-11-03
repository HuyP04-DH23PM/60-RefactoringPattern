using System;

// 🧩 REFRACTORING: Split Temporary Variable (Before)
// Một biến tạm "temp" bị dùng cho nhiều mục đích khác nhau.
public class RectangleBefore
{
    private double height;
    private double width;

    public RectangleBefore(double height, double width)
    {
        this.height = height;
        this.width = width;
    }

    public void PrintValues()
    {
        double temp = 2 * (height + width);
        Console.WriteLine("Perimeter: " + temp);

        temp = height * width;
        Console.WriteLine("Area: " + temp);
    }
}
