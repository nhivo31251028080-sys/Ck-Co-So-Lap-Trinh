using System;
using System.Collections.Generic;
using System.Text;

namespace Ck_Cơ_sở_Lập_Trình
{
    internal class Thithucslt1
    {
        static void Main()
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // Bài 1: Hóa đơn tiền điện
            // Nhập dữ liệu
            Console.Write("Nhập họ tên khách hàng: ");
            string hoTen = Console.ReadLine();
            Console.Write("Nhập chỉ số điện kế tháng trước: ");
            int chiSoCu = int.Parse(Console.ReadLine());
            Console.Write("Nhập chỉ số điện kế tháng này: ");
            int chiSoMoi = int.Parse(Console.ReadLine());

            // Tính toán các giá trị
            int tieuThu = chiSoMoi - chiSoCu;
            double tienDien = tieuThu * 452.45;
            int tienThueKe = 12426;
            double tienPhuThu = tienDien * 0.1;
            double tongTien = tienDien + tienThueKe + tienPhuThu;

            // In hóa đơn đúng định dạng
            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("Hoá đơn tiền điện");
            Console.WriteLine($"Khách hàng : {hoTen}");
            Console.WriteLine($"Chỉ số cũ : {chiSoCu}");
            Console.WriteLine($"Chỉ số mới : {chiSoMoi}");
            Console.WriteLine($"Tiêu thụ : {tieuThu}");
            Console.WriteLine($"Tiền điện : {tienDien:N2} đ");
            Console.WriteLine($"Tiền thuê điện kế {tienThueKe} đ/tháng");
            Console.WriteLine($"Tiền phụ thu 10% tiền điện: {tienPhuThu:N2} đ");
            Console.WriteLine($"Tổng tiền phải trả: {tongTien:N2} đ");
            Console.WriteLine("Yêu cầu tiết kiệm điện");
            Console.WriteLine("------------------------------------------");

            //Bài 2: Giải phương trình bậc nhất
            Console.Write("Nhập hệ số a: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Nhập hệ số b: ");
            double b = double.Parse(Console.ReadLine());

            if (a == 0)
            {
                if (b == 0)
                    Console.WriteLine("Phương trình vô số nghiệm.");
                else
                    Console.WriteLine("Phương trình vô nghiệm.");
            }
            else
            {
                double x = -b / a;
                // Định dạng F5 để luôn hiển thị đúng 5 chữ số phần thập phân
                Console.WriteLine($"X = {x:F5}");
            }
            // Bài 3: Tính tiền mua nhớt và quà tặng
            Console.Write("Nhập số lượng lon nhớt khách hàng mua: ");
            int soLonNhot = int.Parse(Console.ReadLine());

            int giaNhot = 27000;
            int thanhTien = soLonNhot * giaNhot;

            // Cứ 3 lon được 1 nón (chia lấy nguyên)
            int soNon = soLonNhot / 3;
            // Số lon dư (chia lấy phần dư)
            int soLonDu = soLonNhot % 3;
            // Mỗi lon dư được 2 cây viết
            int soViet = soLonDu * 2;

            Console.WriteLine($"Số tiền khách phải trả: {thanhTien} đ");
            Console.WriteLine($"Quà tặng được thưởng: {soNon} cái nón và {soViet} cây viết.");

            //Bài 4: In hình chữ nhật bằng dấu *
            Console.Write("Nhập chiều rộng (số hàng): ");
            int r = int.Parse(Console.ReadLine());
            Console.Write("Nhập chiều dài (số cột): ");
            int d = int.Parse(Console.ReadLine());

            // Vòng lặp ngoài kiểm soát số hàng
            for (int i = 0; i < r; i++)
            {
                // Vòng lặp trong in các dấu * trên cùng 1 hàng
                for (int j = 0; j < d; j++)
                {
                    Console.Write("*");
                }
                // Hết một hàng thì xuống dòng
                Console.WriteLine();
            }

            //Bài 5: Chương trình đoán số
            // Tạo số ngẫu nhiên từ 0 đến 100
            Random rand = new Random();
            int soBiMat = rand.Next(0, 101);

            int soLanDoan = 0;
            int maxLanDoan = 7;
            bool doanDung = false;

            Console.WriteLine("--- CHƯƠNG TRÌNH ĐOÁN SỐ (0-100) ---");

            while (soLanDoan < maxLanDoan)
            {
                soLanDoan++;
                Console.Write($"Lần đoán thứ {soLanDoan}/{maxLanDoan}. Nhập số của bạn: ");
                int doan = int.Parse(Console.ReadLine());

                if (doan == soBiMat)
                {
                    Console.WriteLine("* Bạn đoán đúng");
                    doanDung = true;
                    break; // Thoát vòng lặp ngay lập tức
                }
                else if (doan > soBiMat)
                {
                    Console.WriteLine("* Số bạn đoán lớn hơn");
                }
                else
                {
                    Console.WriteLine("* Số bạn đoán nhỏ hơn");
                }
            }

            if (!doanDung)
            {
                Console.WriteLine($"Bạn đã hết 7 lần đoán! Số bí mật là: {soBiMat}");
            }

            //Bài 6: Thống kê số âm và số dương trong mảng
            Console.Write("Nhập số lượng phần tử của mảng: ");
            int n = int.Parse(Console.ReadLine());
            int[] mang = new int[n];

            // Nhập mảng
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhập phần tử thứ {i}: ");
                mang[i] = int.Parse(Console.ReadLine());
            }

            int demAm = 0, tongAm = 0;
            int demDuong = 0, tongDuong = 0;

            // Duyệt qua mảng để thống kê
            foreach (int x in mang)
            {
                if (x < 0)
                {
                    demAm++;
                    tongAm += x;
                }
                else if (x > 0) // Số 0 không âm cũng không dương
                {
                    demDuong++;
                    tongDuong += x;
                }
            }

            // Xuất kết quả
            Console.WriteLine($"Số lượng số âm: {demAm}, Tổng số âm: {tongAm}");
            Console.WriteLine($"Số lượng số dương: {demDuong}, Tổng số dương: {tongDuong}");

            //Bài 7: Thống kê ký tự hoa, thường và số trong chuỗi
            Console.Write("Nhập vào một chuỗi ký tự S: ");
            string s = Console.ReadLine();

            int hoa = 0, thuong = 0, so = 0;

            foreach (char c in s)
            {
                if (char.IsUpper(c)) hoa++;
                else if (char.IsLower(c)) thuong++;
                else if (char.IsDigit(c)) so++;
            }

            Console.WriteLine($"Trong S có: {hoa} ký tự hoa, {thuong} ký tự thường và {so} ký số.");

            //Bài 8: Đảo giá trị của 2 số thực bằng hàm sử dụng 'ref'
            // Sử dụng từ khóa 'ref' để thay đổi trực tiếp giá trị của biến truyền vào
            static void DaoSoThuc(ref double x, ref double y)
            {
                double temp = x;
                x = y;
                y = temp;
            }

            static void Main()
            {
                Console.Write("Nhập số thực thứ nhất a: ");
                double a = double.Parse(Console.ReadLine());
                Console.Write("Nhập số thực thứ hai b: ");
                double b = double.Parse(Console.ReadLine());

                Console.WriteLine($"Trước khi đảo: a = {a}, b = {b}");

                // Khi gọi hàm phải có từ khóa ref
                DaoSoThuc(ref a, ref b);

                Console.WriteLine($"Sau khi đảo: a = {a}, b = {b}");
            }

            //Bài 9: Làm việc với file ueh.txt
            string filePath = "ueh.txt";

            // 1. Tạo và ghi nội dung vào file ueh.txt
            string[] noiDung = 
             {
              "Cơ sở A: 59C Nguyễn Đình Chiểu - P. Võ Thị Sáu - Q.3",
              "Cơ sở B: 279 Nguyễn Tri Phương - P.5 - Q.10",
              "Cơ sở C: 91 Đường 3/2 - P.11 - Q.10",
              "Cơ sở D: 196 Trần Quang Khải - P. Tân Định - Q.1",
              "Cơ sở E: 54 Nguyễn Văn Thủ - P. Đakao - Q.1",
              "Cơ sở Nguyễn Văn Linh - xã Phong Phú - H. Bình Chánh"
             };
            File.WriteAllLines(filePath, noiDung);
            Console.WriteLine("Đã tạo và ghi file ueh.txt thành công.\n");

            // 2. Đọc file và in ra các dòng LẺ (Dòng 1, Dòng 3, Dòng 5...)
            Console.WriteLine("--- CÁC DÒNG LẺ TRONG FILE ---");
            string[] cacDong = File.ReadAllLines(filePath);

            for (int i = 0; i < cacDong.Length; i++)
            {
                // Trong lập trình, mảng bắt đầu từ vị trí 0 (tương ứng dòng 1 ngoài thực tế - dòng lẻ)
                // Vị trí 2 tương ứng dòng 3... Vì vậy (i % 2 == 0) sẽ lấy các dòng thứ lẻ ngoài đời thực.
                if (i % 2 == 0)
                {
                    Console.WriteLine($"[Dòng {i + 1}]: {cacDong[i]}");
                }
            }
        }
    }
}
