using System;

namespace Task2_TriangleFunc
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Перевірка трикутника");
            
            Console.Write("a: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("b: ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("c: ");
            double c = double.Parse(Console.ReadLine());

            Func<double, double, double, bool> isTriangle =
                (x, y, z) => x + y > z && x + z > y && y + z > x;

            Console.WriteLine(isTriangle(a, b, c)
                ? "Можна утворити трикутник"
                : "Не можна утворити трикутник");

            Console.ReadKey();
        }
    }
}
