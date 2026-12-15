using System;
using System.Threading;
using System.Collections.Generic;
namespace hm4;
enum Grumpiness
{
    Low,
    Medium,
    High
}

struct Ded
{
    public string Name;
    public Grumpiness Level;
    public string[] Phrases;
    public int Bruises;
    public int SwearCount;

    public int CountFinals(params string[] swears)
    {
        int count = 0;
        foreach (string phrase in Phrases)
        {
            foreach (string sw in swears)
            {
                if (phrase.Contains(sw))
                {
                    count++;
                    Bruises++;
                }
            }
        }
        return count;
    }
}

class Program
{
    static int Calc(int[] arr, ref int prod, out double avg, params int[] extra)
    {
        int sum = 0;
        prod = 1;
        foreach (int x in arr)
        {
            sum += x;
            prod *= x;
        }
        avg = (double)sum / arr.Length;
        return sum;
    }

    static void Main()
    {
        Console.WriteLine("Задача 1");
        Random rnd = new Random();
        int[] arr = new int[20];
        for (int i = 0; i < 20; i++)
            arr[i] = rnd.Next(1, 100);

        Console.WriteLine(string.Join(" ", arr));
        Console.WriteLine("Введите два числа из массива для обмена:");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());

        int i1 = Array.IndexOf(arr, a);
        int i2 = Array.IndexOf(arr, b);
        if (i1 != -1 && i2 != -1)
        {
            int temp = arr[i1];
            arr[i1] = arr[i2];
            arr[i2] = temp;
        }
        Console.WriteLine(string.Join(" ", arr));

        Console.WriteLine("Задача 2");
        int[] arr2 = { 1, 2, 3, 4, 5 };
        int prod;
        double avg;
        int sum = Calc(arr2, ref prod, out avg);
        Console.WriteLine("Сумма: " + sum);
        Console.WriteLine("Произведение: " + prod);
        Console.WriteLine("Среднее: " + avg);

        Console.WriteLine("Задача 3");
        while (true)
        {
            string input = Console.ReadLine();
            if (input == null || input.ToLower() == "exit" || input.ToLower() == "закрыть")
                break;

            if (!int.TryParse(input, out int n))
                throw new FormatException("Введено не число");

            if (n >= 0 && n <= 9)
            {
                string[] digits = {
                    "###\n# #\n# #\n# #\n###",
                    " # \n## \n # \n # \n###",
                    "###\n  #\n###\n#  \n###",
                    "###\n  #\n###\n  #\n###",
                    "# #\n# #\n###\n  #\n  #",
                    "###\n#  \n###\n  #\n###",
                    "###\n#  \n###\n# #\n###",
                    "###\n  #\n  #\n  #\n  #",
                    "###\n# #\n###\n# #\n###",
                    "###\n# #\n###\n  #\n###"
                };
                Console.WriteLine(digits[n]);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: число вне диапазона 0-9");
                Thread.Sleep(3000);
                Console.ResetColor();
            }
        }

        Console.WriteLine("Задача 4");
        Ded[] deds = new Ded[5];
        deds[0] = new Ded { Name = "Дед1", Level = Grumpiness.Low, Phrases = new[] { "Проститутки!", "Гады!" }, Bruises = 0, SwearCount = 2 };
        deds[1] = new Ded { Name = "Дед2", Level = Grumpiness.Medium, Phrases = new[] { "Гады!", "Козлы!" }, Bruises = 0, SwearCount = 2 };
        deds[2] = new Ded { Name = "Дед3", Level = Grumpiness.High, Phrases = new[] { "Проститутки!", "Гады!", "Козлы!" }, Bruises = 0, SwearCount = 3 };
        deds[3] = new Ded { Name = "Дед4", Level = Grumpiness.Low, Phrases = new[] { "Гады!" }, Bruises = 0, SwearCount = 1 };
        deds[4] = new Ded { Name = "Дед5", Level = Grumpiness.Medium, Phrases = new[] { "Проститутки!", "Козлы!" }, Bruises = 0, SwearCount = 2 };

        string[] mat = { "Проститутки", "Гады" };
        foreach (Ded d in deds)
        {
            int finals = d.CountFinals(mat);
            Console.WriteLine(d.Name + ": финалов = " + finals + ", синяков = " + d.Bruises);
        }
    }
}