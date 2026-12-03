using Bai03_;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

List<Student> danhSachSV = new List<Student>();
List<Teacher> danhSachGV = new List<Teacher>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("\n================ MENU QUAN LY ================");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Them giao vien");
    Console.WriteLine("3. Xuat danh sach sinh vien");
    Console.WriteLine("4. Xuat danh sach giao vien");
    Console.WriteLine("5. So luong tung danh sach (SV, GV)");
    Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
    Console.WriteLine("7. Xuat danh sach giao vien co dia chi chua \"Quan 9\"");
    Console.WriteLine("8. Xuat sinh vien co diem TB cao nhat thuoc khoa \"CNTT\"");
    Console.WriteLine("9. Thong ke so luong tung xep loai sinh vien");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");
    string? luaChon = Console.ReadLine();

    switch (luaChon)
    {
        case "1": ThemSinhVien(); break;
        case "2": ThemGiaoVien(); break;
        case "3": XuatDanhSachSV(danhSachSV); break;
        case "4": XuatDanhSachGV(danhSachGV); break;
        case "5": ThongKeSoLuong(); break;
        case "6": XuatSVKhoaCNTT(); break;
        case "7": XuatGVQuan9(); break;
        case "8": XuatSVMaxDiemCNTT(); break;
        case "9": ThongKeXepLoai(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("Lua chon khong hop le!"); break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey();
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");
    Console.Write("Ma so: ");
    string maSo = Console.ReadLine() ?? "";
    Console.Write("Ho ten: ");
    string hoTen = Console.ReadLine() ?? "";
    Console.Write("Khoa: ");
    string khoa = Console.ReadLine() ?? "";
    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

    danhSachSV.Add(new Student(maSo, hoTen, diemTB, khoa));
    Console.WriteLine("=> Them sinh vien thanh cong!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THEM GIAO VIEN ---");
    Console.Write("Ma so: ");
    string maSo = Console.ReadLine() ?? "";
    Console.Write("Ho ten: ");
    string hoTen = Console.ReadLine() ?? "";
    Console.Write("Dia chi: ");
    string diaChi = Console.ReadLine() ?? "";

    danhSachGV.Add(new Teacher(maSo, hoTen, diaChi));
    Console.WriteLine("=> Them giao vien thanh cong!");
}

void XuatDanhSachSV(IEnumerable<Student> ds)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var sv in ds) Console.WriteLine(sv);
}

void XuatDanhSachGV(IEnumerable<Teacher> ds)
{
    Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var gv in ds) Console.WriteLine(gv);
}

void ThongKeSoLuong()
{
    Console.WriteLine("\n--- SO LUONG TUNG DANH SACH ---");
    Console.WriteLine($"Tong so sinh vien: {danhSachSV.Count}");
    Console.WriteLine($"Tong so giao vien: {danhSachGV.Count}");
}

void XuatSVKhoaCNTT()
{
    var ketQua = danhSachSV.Where(sv =>
        sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachSV(ketQua);
}

void XuatGVQuan9()
{
    var ketQua = danhSachGV.Where(gv =>
        gv.DiaChi.Contains("Quận 9", StringComparison.OrdinalIgnoreCase) ||
        gv.DiaChi.Contains("Quan 9", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachGV(ketQua);
}

void XuatSVMaxDiemCNTT()
{
    var svCNTT = danhSachSV
        .Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (!svCNTT.Any())
    {
        Console.WriteLine("\nKhong co sinh vien nao thuoc khoa CNTT.");
        return;
    }

    double maxDiem = svCNTT.Max(sv => sv.DiemTB);
    var ketQua = svCNTT.Where(sv => sv.DiemTB == maxDiem);
    XuatDanhSachSV(ketQua);
}

void ThongKeXepLoai()
{
    Console.WriteLine("\n--- THONG KE XEP LOAI SINH VIEN ---");
    if (!danhSachSV.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }

    var thongKe = danhSachSV
        .GroupBy(sv => XepLoai(sv.DiemTB))
        .Select(g => new { Loai = g.Key, SoLuong = g.Count() });

    foreach (var item in thongKe)
    {
        Console.WriteLine($"Xep loai {item.Loai,-12}: {item.SoLuong} sinh vien");
    }
}

string XepLoai(double diem)
{
    if (diem >= 9.0) return "Xuat sac";
    if (diem >= 8.0) return "Gioi";
    if (diem >= 7.0) return "Kha";
    if (diem >= 5.0) return "Trung binh";
    if (diem >= 4.0) return "Yeu";
    return "Kem";
}

double NhapSoThuc(string thongBao, double min, double max)
{
    double gtri;
    while (true)
    {
        Console.Write(thongBao);
        if (double.TryParse(Console.ReadLine(), out gtri) && gtri >= min && gtri <= max)
            return gtri;
        Console.WriteLine($"=> Gia tri khong hop le, nhap lai (tu {min} den {max}).");
    }
}