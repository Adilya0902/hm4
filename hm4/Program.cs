using System;
namespace hm4
class Program
{
    static int Factorial(int n)
    {
        if (n == 0 || n == 1) return 1;
        return n * Factorial(n - 1);
    }

    static void Main()
    {
        Console.WriteLine("Упражнение 5.4");
        Console.WriteLine("Введите число для вычисления факториала:");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(Factorial(n));
    }
}