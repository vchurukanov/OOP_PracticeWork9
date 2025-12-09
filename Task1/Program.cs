using System;

namespace Task1_FxLambda
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Введіть x: ");
            double x = double.Parse(Console.ReadLine());

            Func<double, double> positive = v => v * v + 4;
            Func<double, double> nonPositive = v => 4 * v - 1;

            double result = x > 0 ? positive(x) : nonPositive(x);

            Console.WriteLine($"F(x) = {result}");
            Console.ReadKey();
        }
    }
}
