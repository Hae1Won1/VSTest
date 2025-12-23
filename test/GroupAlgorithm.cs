using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    class GroupAlgorithm
    {
        class Record
        {
            public string Name { get; set; }
            public int Quantity { get; set; }
        }

        static void Main()
        {
            // Record data 목업
            List<Record> GetAll()
            {
                return new List<Record>
            {
                new Record { Name = "RADIO", Quantity = 3 },
                new Record { Name = "TV", Quantity = 1 },
                new Record { Name = "RADIO", Quantity = 2 },
                new Record { Name = "DVD", Quantity = 4 }
            };
            }

            // List<Record> 출력용 로컬 함수
            void PrintData(string message, List<Record> data)
            {
                Console.WriteLine(message);
                foreach (var item in data)
                {
                    Console.WriteLine($"{item.Name,5} - {item.Quantity}");
                }
            }

            // 입력
            List<Record> records = GetAll();
            List<Record> groups = new List<Record>();
            int N = records.Count;

            // 처리 : 그룹 알고리즘(SORT -> SUM -> GROUP)
            for (int i = 0; i < N - 1; i++)
            {
                for (int j = i + 1; j < N; j++)
                {
                    // 이름 기준 정렬
                    if (String.Compare(records[i].Name, records[j].Name) > 0)
                    {
                        var t = records[i];
                        records[i] = records[j];
                        records[j] = t;
                    }
                }
            }

            // 그룹 소계
            int subtotal = 0;
            for (int i = 0; i < N; i++)
            {
                subtotal += records[i].Quantity;
                if ((i + 1) == N || (records[i].Name != records[i + 1].Name))
                {
                    // 다음 레코드가 없거나 현재 레코드와 다름 레코드가 다르면 저장
                    groups.Add(new Record
                    {
                        Name = records[i].Name, // 그룹의 키로 지정(소계로 합산한 개체들은 모두 동일한 Name)
                        Quantity = subtotal // 소계
                    });
                    subtotal = 0;
                }
            }

            // 출력
            PrintData("[1] 정렬된 원본 데이터 : ", records);
            PrintData("[2] 이름으로 그룹화된 데이터 : ", groups);
            PrintData("[3] LINQ로 그룹화된 데이터 : ",
                            records.GroupBy(r => r.Name).Select(g => new Record { Name = g.Key, Quantity = g.Sum(n => n.Quantity) })
                            .ToList());
        }
        
    }
}

