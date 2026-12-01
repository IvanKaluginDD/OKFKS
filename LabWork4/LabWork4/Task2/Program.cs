using System;
using System.Linq;

class Task2
{
    static void Main()
    {
        double[] setA = { 20, 21, 20, 22, 21, 20, 21, 22, 20, 21, 20, 22 };
        double[] setB = { 20, 21, 20, 22, 21, 29, 21, 22, 20, 21, 20, 22 };

        Check("Набор A", setA);
        Check("Набор B", setB);
    }

    static void Check(string name, double[] data)
    {
        Console.WriteLine($"--- {name} ---");

        double m1 = data.Average();
        double sum = data.Sum(x => Math.Pow(x - m1, 2));
        double sigma = Math.Sqrt(sum / data.Length);

        double res1 = sigma == 0 ? m1 : data.Where(x => Math.Abs(x - m1) <= 2 * sigma).Average();
        double res2 = data.Where(x => x >= 15 && x <= 30).Average();

        Console.WriteLine($"АЛГ1: {res1:F2}");
        Console.WriteLine($"АЛГ2: {res2:F2}");

        if (Math.Abs(res1 - res2) > 1.0)
        {
            Console.WriteLine("Найдены выбросы в данных!");
        }
        Console.WriteLine();
    }
}
