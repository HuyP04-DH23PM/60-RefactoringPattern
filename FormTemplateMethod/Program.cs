// Program.cs
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Before Refactoring ===");
        SiteBefore residentialBefore = new ResidentSiteBefore();
        SiteBefore lifelineBefore = new LifeLineSiteBefore();

        Console.WriteLine($"Resident Bill (Before): {residentialBefore.GetBillAmount(100)}");
        Console.WriteLine($"LifeLine Bill (Before): {lifelineBefore.GetBillAmount(100)}");

        Console.WriteLine("\n=== After Refactoring ===");
        SiteAfter residentialAfter = new ResidentSiteAfter();
        SiteAfter lifelineAfter = new LifeLineSiteAfter();

        Console.WriteLine($"Resident Bill (After): {residentialAfter.GetBillAmount(100)}");
        Console.WriteLine($"LifeLine Bill (After): {lifelineAfter.GetBillAmount(100)}");
    }
}
