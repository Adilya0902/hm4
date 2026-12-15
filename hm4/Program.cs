using System;
namespace hm4;
class Program
{
    static int Fib(int n)
    {
        if (n <= 2) return 1;
        return Fib(n - 1) + Fib(n - 2);
    }

    static void Main()
    {
        Console.WriteLine("Домашнее задание 5.2");
        Console.WriteLine("Введите n:");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(Fib(n));
    }
}