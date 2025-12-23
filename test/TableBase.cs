using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace test
{
    public abstract class TableBase
    {
        public int Id { get; set; }
        public bool Active {  get; set; }
        
        //static void Main()
        //{
        //    TableBase t = new TableBase();
        //}
    }

}
