
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        int h = 0;
        

        for (int i = 1; i <= n; i++)
        {
            Console.Write($"{i}; Ekzamen 1: ");
            int q1 = int.Parse(Console.ReadLine());

            Console.Write($"{i}; Ekzamen 2: ");
            int q2 = int.Parse(Console.ReadLine());

            if (q1 == 2 || q2 == 2)
                h++;
        }
        Console.WriteLine($"{h}");

    }
}