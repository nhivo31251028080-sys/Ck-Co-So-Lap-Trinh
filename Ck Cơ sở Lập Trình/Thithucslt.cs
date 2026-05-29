namespace Ck_Cơ_sở_Lập_Trình
{
    internal class Thithucslt
    {
        static void Main1(string[] args)
        {
            //Bài 1: Hóa đơn tiền nước
            string hoTen;
            int cu, moi;
            Console.Write("Nhap ho ten khach hang: ");
            hoTen = Console.ReadLine();
            do
            {
                Console.WriteLine("Nhap chi so cu: ");
                cu = int.Parse(Console.ReadLine());
                Console.WriteLine("Nhap chi so moi: ");
                moi = int.Parse(Console.ReadLine());
                if (cu < 0 || moi < 0 || moi < cu)
                {
                    Console.WriteLine("Chi so khong hop le, vui long nhap lai!");
                }
            } while (cu < 0 || moi < 0 || moi < cu);
            int soNuoc = moi - cu;
            double tienNuoc;
            if (soNuoc <= 50) 
            {
                tienNuoc = soNuoc * 8000;
            }
            else if (soNuoc <= 100)
            {
                tienNuoc = 50 * 8000 + (soNuoc - 50) * 10000;
            }
            else 
            {
                tienNuoc = 50 * 8000 + 50 * 10000 + (soNuoc - 100) * 12000;
            }
            double phuPhi = tienNuoc * 0.05;
            double vat = (tienNuoc + phuPhi) * 0.10;
            double tong = tienNuoc + phuPhi + vat;

            Console.WriteLine("Khach hang: " + hoTen);
            Console.WriteLine("Chi so cu: " + cu);
            Console.WriteLine("Chi so moi: " + moi);
            Console.WriteLine("So nuoc: " + soNuoc);
            Console.WriteLine("Tien nuoc: " + tienNuoc.ToString("N0"));
            Console.WriteLine("Phu phi: " + phuPhi.ToString("N0"));
            Console.WriteLine("Vat: " + vat.ToString("N0"));
            Console.WriteLine("Tong tien: " + tong.ToString("N0"));

            //Bài 2: Di chuyển ký tự trong hình chữ nhật
            Console.Write("Nhap ky tu: ");
            char kyTu = Console.ReadKey().KeyChar;

            Console.Write("\nNhap toc do (ms): ");
            int delay = int.Parse(Console.ReadLine());

            int left = 10;
            int top = 5;

            int width = 30;
            int height = 10;

            int x = left;
            int y = top;

            Console.Clear();

            while (true)
            {
                // Nhan phim bat ky de dung
                if (Console.KeyAvailable)
                {
                    Console.ReadKey(true);
                    break;
                }

                // Sang phai
                for (x = left; x < left + width; x++)
                {
                    MoveChar(kyTu, x, top, delay);
                    if (Console.KeyAvailable) return;
                }

                // Xuong duoi
                for (y = top; y < top + height; y++)
                {
                    MoveChar(kyTu, left + width, y, delay);
                    if (Console.KeyAvailable) return;
                }

                // Sang trai
                for (x = left + width; x > left; x--)
                {
                    MoveChar(kyTu, x, top + height, delay);
                    if (Console.KeyAvailable) return;
                }

                // Len tren
                for (y = top + height; y > top; y--)
                {
                    MoveChar(kyTu, left, y, delay);
                    if (Console.KeyAvailable) return;
                }
            }
        }

        static void MoveChar(char ch, int x, int y, int delay)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(ch);

            Thread.Sleep(delay);

            Console.SetCursorPosition(x, y);
            Console.Write(" ");

            //Bài 3: Thống kê phần tử trong ma trận
            int n;

            Console.Write("Nhap n = ");
            n = int.Parse(Console.ReadLine());

            int[,] a = new int[n, n];

            Console.WriteLine("Nhap ma tran:");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.Write("Nhap k = ");
            int k = int.Parse(Console.ReadLine());

            int count = 0;
            int sum = 0;
            int min = int.MaxValue;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (a[i, j] < k && a[i, j] % 2 != 0)
                    {
                        count++;
                        sum += a[i, j];

                        if (a[i, j] < min)
                        {
                            min = a[i, j];
                        }
                    }
                }
            }

            if (count == 0)
            {
                Console.WriteLine("Khong ton tai");
                return;
            }

            double avg = (double)sum / count;

            Console.WriteLine("So luong = " + count);
            Console.WriteLine("Trung binh cong = " + avg);
            Console.WriteLine("Gia tri nho nhat = " + min);

            Console.WriteLine("Vi tri cac phan tu nho nhat:");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (a[i, j] == min)
                    {
                        Console.WriteLine($"({i},{j})");
                    }
                }
            }

            //Bài 4: Thống kê ký tự trong chuỗi
            Console.Write("Nhap chuoi S: ");
            string s = Console.ReadLine();

            Console.WriteLine("Do dai chuoi = " + s.Length);

            int letter = 0;
            int special = 0;

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];

                bool isLetter =
                    (c >= 'a' && c <= 'z') ||
                    (c >= 'A' && c <= 'Z');

                bool isDigit =
                    (c >= '0' && c <= '9');

                if (isLetter)
                    letter++;

                if (!isLetter && !isDigit && c != ' ')
                    special++;
            }

            Console.WriteLine("So chu cai = " + letter);
            Console.WriteLine("Ky tu dac biet = " + special);

            Console.Write("Chuoi bien doi: ");

            bool dauTu = true;

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];

                if (c == ' ')
                {
                    Console.Write(c);
                    dauTu = true;
                }
                else
                {
                    if (dauTu)
                    {
                        if (c >= 'A' && c <= 'Z')
                            c = (char)(c + 32);

                        dauTu = false;
                    }
                    else
                    {
                        if (c >= 'a' && c <= 'z')
                            c = (char)(c - 32);
                    }

                    Console.Write(c);
                }
            }

            Console.WriteLine();

            Console.Write("Dao nguoc tu: ");

            int end = s.Length - 1;

            while (end >= 0)
            {
                while (end >= 0 && s[end] == ' ')
                    end--;

                if (end < 0)
                    break;

                int start = end;

                while (start >= 0 && s[start] != ' ')
                    start--;

                for (int i = start + 1; i <= end; i++)
                {
                    Console.Write(s[i]);
                }

                Console.Write(" ");

                end = start - 1;
            }
        }
    }
    
}
