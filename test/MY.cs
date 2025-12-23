using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    internal class MY
    {
        public int hello { get; set; }
        private int myVar;

        public int MyProperty
        {
            get { return myVar; }
            set { myVar = value; }
        }

    }
   
    class Your
    {
        public override string ToString()
        {
            return "새로운 반환 문자열 지정";
        }
    }

    class ToStringMethod
    {
        static void Main()
        {
            MY my = new MY();
            Console.WriteLine(my);

            Your your = new Your();
            Console.WriteLine(your);
        }
    }
}
