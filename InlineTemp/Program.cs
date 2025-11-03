using System;

class Program
{
    static void Main()
    {
        // ✅ Khởi tạo đối tượng trước và sau refactor
        var orderBefore = new Order_Before();
        var orderAfter = new Order_After();

        var before = new DiscountBefore();
        var after = new DiscountAfter();

        Console.WriteLine("=== Before Refactoring ===");
        Console.WriteLine(before.HasDiscount(orderBefore));

        Console.WriteLine("=== After Refactoring ===");
        Console.WriteLine(after.HasDiscount(orderAfter));
    }
}
