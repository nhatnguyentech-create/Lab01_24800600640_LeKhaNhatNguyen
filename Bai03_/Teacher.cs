using System;
using System.Collections.Generic;
using System.Text;

namespace Bai03_
{
    public class Teacher : Person
    {
        public string DiaChi { get; set; }

        public Teacher(string maSo, string hoTen, string diaChi)
            : base(maSo, hoTen)
        {
            DiaChi = diaChi;
        }

        public override string ToString()
        {
            return $"MaGV: {MaSo} | HoTen: {HoTen} | DiaChi: {DiaChi}";
        }
    }
}
