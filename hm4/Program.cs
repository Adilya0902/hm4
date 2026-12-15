using System;
namespace hm4;
class Program
{
    static bool Factorial(int n, out int result)
    {
        result = 1;
        try
        {
            checked
            {
                for (int i = 1; i <= n; i++)
                {
                    result *= i;
                }
            }
            return true;
        }
        catch (OverflowException)
        {
            result = 0;
            return false;
        }
    }

    static void Main()
    {
        Console.WriteLine("Упражнение 5.3");
        Console.WriteLine("Введите число для вычисления факториала:");
        int n = int.Parse(Console.ReadLine());
        if (Factorial(n, out int res))
            Console.WriteLine(res);
        else
            Console.WriteLine("Переполнение");
    }
}