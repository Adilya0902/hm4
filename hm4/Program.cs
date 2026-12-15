using System;
namespace hm4;
class Program
{
    static int Nod(int a, int b)
    {
        while (b != 0)
        {
            int t = b;
            b = a % b;
            a = t;
        }
        return a;
    }

    static int Nod(int a, int b, int c)
    {
        return Nod(Nod(a, b), c);
    }

    static void Main()
    {
        Console.WriteLine("Домашнее задание 5.1");
        Console.WriteLine("Введите три натуральных числа:");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());
        Console.WriteLine(Nod(a, b));
        Console.WriteLine(Nod(a, b, c));
    }
}