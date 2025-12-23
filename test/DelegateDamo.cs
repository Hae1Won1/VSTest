using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    internal class DelegateDamo
    {
        static void Hi() => Console.WriteLine("안녕하세요");
        delegate void SayDelegate();

        static void Main()
        {
            SayDelegate say = Hi;
            say();

            var hi = new SayDelegate(Hi);
            hi();
        }
    }
}
