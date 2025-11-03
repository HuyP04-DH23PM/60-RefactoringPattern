using System;

class Program
{
    static void Main()
    {
        var before = new BannerBefore("Mac", "IE", 2);
        var after = new BannerAfter("Mac", "IE", 2);

        Console.WriteLine("=== Before Refactoring ===");
        before.RenderBanner();

        Console.WriteLine("=== After Refactoring ===");
        after.RenderBanner();
    }
}
