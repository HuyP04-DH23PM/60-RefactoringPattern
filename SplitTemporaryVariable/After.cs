using System;

// 🧩 REFRACTORING: Split Temporary Variable (After)
// Tách mỗi mục đích của biến "temp" thành biến riêng: perimeter và area.
public class RectangleAfter
{
    private double height;
    private double width;

    public RectangleAfter(double height, double width)
    {
        this.height = height;
        this.width = width;
    }

    public void PrintValues()
    {
        double perimeter = 2 * (height + width);
        Console.WriteLine("Perimeter: " + perimeter);

        double area = height * width;
        Console.WriteLine("Area: " + area);
    }
}
