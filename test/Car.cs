using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    public class Car
    {
        private string[] names;  // 필드 : 배열 형식 필드

        // 생성자 : 생성자 매개변수로 필드의 요소 수 생성
        public Car(int length)
        {
            names = new string[length]; // 넘어온 길이만큼 문자열 배열 생성
        }

        // 속성 : 읽기 전용 속성
        //public int Length
        //{
        //    get
        //    {
        //        return names.Length;
        //    }
        //}
        public int Length  { get => names.Length;  }

        // 인덱서 : this[] 키워드를 사용한 속성의 확장(배열) 형식
        public string this[int index]
        {
            get
            {
                return names[index];
            }
            set
            {
                names[index] = value;
            }
        }
    }
}
