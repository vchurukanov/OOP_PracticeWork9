using System;

namespace Task3_PredicateDiv5
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Введіть число: ");
            int num = int.Parse(Console.ReadLine());

            Predicate<int> isDiv5 = n => n % 5 == 0;

            Console.WriteLine(isDiv5(num)
                ? "Ділиться на 5"
                : "Не ділиться на 5");

            Console.ReadKey();
        }
    }
}
