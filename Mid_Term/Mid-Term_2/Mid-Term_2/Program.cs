using System;

class Program
{
    static void Main(string[] args)
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());

        if (isTriangle(a, b, c)) {
           if (isRightTriangle(a, b, c))
            {
                Console.WriteLine("Day la tam giac vuong");
            } else
            {
                Console.WriteLine("Day la tam giac thuong");
            }
        } else
        {
            Console.WriteLine("Day khong phai tam giac");
        }
    }

    static bool isTriangle(int a, int b, int c)
    {
        return a > 0 && b > 0 && c > 0 && a + b > c && a + c > b && b + c > a;
    }

    static bool isRightTriangle(int a, int b, int c)
    {
        return a * a + b * b == c * c || a * a + c * c == b * b || b * b + c * c == a * a;
    }
}