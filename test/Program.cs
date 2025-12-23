using System;

public class ParamsFunctionDemo
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="numbers">숫자 배열</param>
    /// <param name="a">테스트</param>
    /// <returns>반환값</returns>
    public static int Sum(int[] numbers, int a)
    {
        int total = 0;
        foreach (int n in numbers)
        {
            total += n;
        }
        return total;
    }

   //public static void Main()
   // {
   //     // Sum 메서드를 호출하여 정수 여러 개를 전달
   //     int result = Sum(1, 2, 3, 4);
   //     Console.WriteLine(result);
   // }

}