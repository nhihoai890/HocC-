using System;
 class Bai3
 {
    public static void KiemTraDoiXung()
    {
        Console.Write("Nhap Chuoi :  ");
        string input = Console.ReadLine();

         string s = "";
        foreach (char c in input)
        {
            if (c != ' ')
                s += c;
        }

        bool doiXung = true;
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            if (s[left] != s[right])
            {
                doiXung = false;
                break;
            }
            left++;
            right--;
        }

        if (doiXung)
            Console.WriteLine("Chuoi doi xung.");
        else
            Console.WriteLine("Chuoi khong doi xung.");

    }
    
 }


 