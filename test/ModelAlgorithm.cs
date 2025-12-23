using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    using System;
    using System.Linq;

    class ModelAlgorithm
    {
        static void Main()
        {
            // 입력
            int[] scores = { 1, 3, 4, 3, 5 };
            int[] indexes = new int[scores.Length + 1];
            int max = int.MinValue;
            int mode = 0;

            for (int i = 0; i < scores.Length; i++)
            {
                int now = ++indexes[scores[i]];
                if (max < now)
                {
                    max = now;
                    mode = scores[i];
                }
            }
            Console.WriteLine($"최빈값(문) : {mode} -> {max}번 나타남");
            // 값은 값 끼리 그룹화 한 뒤 내림차순 정렬하여 첫번째 멤버를 추출한다
            var q = scores.GroupBy(v => v).OrderByDescending(g => g.Count()).First();
            int modeCount = q.Count();
            int frequency = q.Key;
            Console.WriteLine($"최빈값(식) : {frequency} -> {modeCount}번 나타남");
        }
    }
}
