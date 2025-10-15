using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hansı taski isletmek isteyirsensə daxil et:");
        task1();
        task2();
        task3();
    }

    // 1) Hər sözün ilk hərfini böyük, qalanlarını kiçik et
    static void task1()
    {
        Console.ReadLine();
        string a = Console.ReadLine().Trim();
        string[] b = a.Split(' '); 

        for (int i = 0; i < b.Length; i++)
        {
            if (!string.IsNullOrEmpty(b[i]))
            {
                string soz = b[i];
                b[i] = soz.Substring(0, 1).ToUpper() + soz.Substring(1).ToLower();
            }
        }

        string c = string.Join(" ", b); 
        Console.WriteLine(c);
    }

    // 2) Xüsusi simvolları sil (yalnız hərf və rəqəmlər qalsın)
    static void task2()
    {
        Console.ReadLine();
        string s = Console.ReadLine();
        string a = String.Empty;

        for (int i = 0; i < s.Length; i++) 
        {
            char c = s[i];
            if (char.IsLetterOrDigit(c))
                a += c;
        }

        Console.WriteLine(a);
    }

    // 3) Sətir “.com” ilə bitir mi?
    static void task3()
    {
        Console.ReadLine();
        string a = Console.ReadLine().Trim();

        if (a.EndsWith(".com")) 
            Console.WriteLine("Setir .com ile bitir");
        else
            Console.WriteLine("Setir .com ile bitmir");
    }
}
