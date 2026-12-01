using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 4, 7, 2, 9, 5, 7, 1, 8, 3, 6 };

        int n = int.Parse(Console.ReadLine());

        int count = 0;
        foreach (int i in numbers)
        {
            if (i == n)
            {
                Console.WriteLine("So da ton tai trong mang");
                break;
            }
            count++;
        }

        if (count == 10) Console.WriteLine("So khong ton tai trong mang");
    }
    
}