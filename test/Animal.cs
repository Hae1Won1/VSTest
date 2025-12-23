using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    internal class Animal
    {
        public void Eat() => Console.WriteLine("밥을 먹습니다.");
    }
    sealed class Cat : Animal { }

    //class MyCat : Cat
    //{

    //}
}
