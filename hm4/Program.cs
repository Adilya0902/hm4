using System;
namespace hm4;

class Program
{
    static void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    static void Main()
    {
        Console.WriteLine("Упражнение 5.2");
        Console.WriteLine("Введите два числа для обмена:");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        Swap(ref a, ref b);
        Console.WriteLine(a + " " + b);
    }
}