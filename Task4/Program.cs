using System;

namespace Task4_BlockLambdaDigits
{
    internal class Program
    {
        static void Main()
        {
            string mix = "A3B7K9F2";

            Func<string, (int sum, int max)> calc = str =>
            {
                int sum = 0;
                int max = 0;

                foreach (char ch in str)
                {
                    if (char.IsDigit(ch))
                    {
                        int d = ch - '0';
                        sum += d;
                        if (d > max) max = d;
                    }
                }

                return (sum, max);
            };

            var result = calc(mix);

            Console.WriteLine($"Рядок: {mix}");
            Console.WriteLine($"Сума цифр: {result.sum}");
            Console.WriteLine($"Максимальна цифра: {result.max}");

            Console.ReadKey();
        }
    }
}
