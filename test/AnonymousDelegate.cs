using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace test
{


class AnonymousDelegate
    {
        delegate void SayDelegate(int a);
        static void Main()
        {
            // delegate 키워드로 함수를 바로 정의해서 사용
            //SayDelegate say = delegate (int n)
            //{
            //    Console.WriteLine("반갑습니다." + n);
            //};


            SayDelegate say = Hi => Console.WriteLine(Hi + 1);
            say(1);
        }
    }
}
