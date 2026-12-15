using System;
namespace hm4
class Program
{
    static int GetMax(int a, int b)
    {
        return a > b ? a : b;
    }

    static void Main()
    {
        Console.WriteLine("Упражнение 5.1");
        Console.WriteLine("Введите два целых числа:");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine(GetMax(a, b));
    }
}