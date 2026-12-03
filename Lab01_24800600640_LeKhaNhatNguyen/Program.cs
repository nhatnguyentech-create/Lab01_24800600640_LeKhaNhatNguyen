// nhan ky tu tieng Viet
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Chương trình nhập 03 số");

// khai báo 3 biến
int a = 0, b = 0, c = 0;

// nhận giá trị từ màn hình
Console.WriteLine("Nhập số a: ");
a = int.Parse(Console.ReadLine());

Console.WriteLine("Nhập số b: ");
b = int.Parse(Console.ReadLine());

Console.WriteLine("Nhập số c: ");
c = int.Parse(Console.ReadLine());

// tính các giá trị
int sum = a + b + c;
double av = sum / 3.0;
int max = a;

// Cộng 3 số với nhau
Console.WriteLine($"Tổng 03 số là: {sum}");

// Tính trung bình cộng
Console.WriteLine($"TBC 03 số là: {av}");

// Tìm giá trị lớn nhất và nhỏ nhất
if (b > max)
    max = b;

if (c > max)
    max = c;


// Xuất kết quả
Console.WriteLine($"Số lớn nhất là: {max}");
Console.ReadKey();
