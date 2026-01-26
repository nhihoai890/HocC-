using System;

class Bai2
{
    public static void DemSoTu()
    {
        Console.Write("Nhap Chuoi : ");
        string input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("So tu: 0");
            return;
        }

        input = input.Trim();

        if(input == "")
        {
            Console.WriteLine("So tu: 0");
            return;
        }

        string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine("So tu: " + words.Length);
    }
}