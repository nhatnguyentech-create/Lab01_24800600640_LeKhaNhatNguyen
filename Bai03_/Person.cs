using System;
using System.Collections.Generic;
using System.Text;

namespace Bai03_
{
    public class Person
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }

        public Person(string maSo, string hoTen)
        {
            MaSo = maSo;
            HoTen = hoTen;
        }
    }
}
