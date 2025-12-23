//using System;
//using System.Text.RegularExpressions;

//class RegexReplace
//{
//    static void Main()
//    {
//        string s = "안녕하세요.     반갑습니다.     또 만나요.";
//        var regex = new Regex("\\s+"); // 하나 이상의 공백 패턴 검사
//        string r = regex.Replace(s, " ");
//        Console.WriteLine(s);
//        Console.WriteLine(r);

//        Console.WriteLine(new String('*', 6));
//    }
//}
//using System;
//using System.Text;

//public class Example
//{
//    public static void Main(string[] args)
//    {
//        StringBuilder sb = new StringBuilder(); // ① StringBuilder 클래스의 인스턴스 생성

//        sb.Append("January\n");
//        sb.Append("February\n");
//        sb.AppendLine("March"); // AppendLine은 "\r\n"을 추가합니다.

//        // Console.WriteLine()은 객체를 인수로 받으면 내부적으로 그 객체의 ToString()을 호출합니다.
//        Console.WriteLine(sb); // ② sb.ToString()과 동일하게 동작합니다.

//        Console.WriteLine("------------------");

//        // sb.ToString()을 명시적으로 호출해도 결과는 같습니다.
//        Console.WriteLine(sb.ToString()); // ③ ToString() 메서드로 string으로 변환 후 출력
//    }
//}
//Exception 클래스 사용

using System;

class ExceptionDemo
{
    static void Main()
    {
        try
        {
            int[] arr = new int[2];
            arr[100] = 1234;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
