using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtractMethod
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== BEFORE REFACTORING ===");
            var before = new CustomerBefore("Huy", 1500);
            before.PrintOwing();

            Console.WriteLine("\n=== AFTER REFACTORING ===");
            var after = new CustomerAfter("Huy", 1500);
            after.PrintOwing();

            Console.WriteLine("\n✅ Kết thúc demo Extract Method");
        }
    }
}
