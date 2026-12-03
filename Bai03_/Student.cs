using System;
using System.Collections.Generic;
using System.Text;

namespace Bai03_
{
    public class Student : Person
    {
        public double DiemTB { get; set; }
        public string Khoa { get; set; }

        public Student(string maSo, string hoTen, double diemTB, string khoa)
            : base(maSo, hoTen)
        {
            DiemTB = diemTB;
            Khoa = khoa;
        }

        public override string ToString()
        {
            return $"MaSV: {MaSo} | HoTen: {HoTen} | Khoa: {Khoa} | DiemTB: {DiemTB:0.00}";
        }
    }
}
