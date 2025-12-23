using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace test
{
    class YieldReturn
    {
        // 반복기(이터레이터) 구현 : MultiData() 메서드는 세 번 반복해서 문자열이 반환됨
        static IEnumerable MultiData()
        {
            yield return "Hello";
            yield return "World";
            yield return "C#";
        }

        static void Main()
        {
            // 반복기를 foreac 문으로 호출해서 사용
            foreach (var item in MultiData())
            {
                Console.WriteLine(item);
            }
        }
    }
}