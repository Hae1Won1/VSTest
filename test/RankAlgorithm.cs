using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    using System;
    using System.Linq;

    class RankAlgorithm
    {
        static void Main()
        {
            int[] scores = { 90, 80, 100, 95, 80 };
            int[] rankings = Enumerable.Repeat(1, 5).ToArray();

            for (int i = 0; i < scores.Length; i++)
            {
                rankings[i] = 1;
                for (int j = 0; j < scores.Length; j++)
                {
                    if (scores[i] < scores[j])
                    {
                        rankings[i]++; // 공통 자료에 대해서는 공동 높은 순위
                    }
                }
            }

            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine($"{scores[i],3}점 : {rankings[i]}등");
            }
        }
    }
}

