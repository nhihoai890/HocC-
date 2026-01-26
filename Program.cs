using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Chuan hoa chuoi ho ten");
            Console.WriteLine("2. Dem so tu trong chuoi");
            Console.WriteLine("3. Kiem tra chuoi doi xung");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon chuc nang: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Bai1.ChuanHoaHoTen();
                    break;
                case "2":
                    Bai2.DemSoTu();
                    break;
                case "3":
                    Bai3.KiemTraDoiXung();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }
        }
    }
}
