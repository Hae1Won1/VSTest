using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    class DateTimeTryParse
    {
        static void Main()
        {
            if (DateTime.TryParse("2025-01-01", out var dt))
            {
                Console.WriteLine(dt);
            }
            Console.WriteLine(dt);
        }
    }
}
