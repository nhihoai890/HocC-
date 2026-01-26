using System;

class Bai1
{
    public static void ChuanHoaHoTen()
    {
        Console.Write("Nhap ho ten: ");
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Loi: Chuoi null hoac rong.");
            return;
        }

        input = input.Trim();
        string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        string result = "";
        foreach (string word in words)
        {
            string w = char.ToUpper(word[0]) + word.Substring(1).ToLower();
            result += w + " ";
        }

        Console.WriteLine("Ho ten sau khi chuan hoa:");
        Console.WriteLine(result.Trim());
    }
}
