using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    using System;
    /// <summary>
    /// 할루
    /// </summary>
    class SortAlgorithm
    {
        static void Main()
        {
            // 입력 : Data Structure
            int[] data = { 3, 2, 1, 5, 4 };
            int N = data.Length;

            // 처리 : 선택 정렬 알고리즘
            for (int i = 0; i < N - 1; i++)
            {
                for (int j = i; j < N; j++)
                {
                    if (data[i] > data[j])
    
                {
                        int temp = data[i];
                        data[i] = data[j];
                        data[j] = temp;
                    }
                }
            }

            // 출력 : Console, Desktop, Whb, Mobile, ...
            for (int i = 0; i < N; i++)
            {
                Console.Write($"{data[i]}\t");
            }
        }
    }
}
