using System;

namespace root_newton
{
    class Program
    {
        static void Main(string[] args)
        {
            // Шукаємо корінь рівняння f(x) = x^3 - x - 2 = 0
            double x0 = 1.5; // початкове наближення
            double eps = 1e-6; // точність
            double x = x0;

            // Функція та її похідна
            Func<double, double> f = (t) => t * t * t - t - 2;
            Func<double, double> df = (t) => 3 * t * t - 1;

            // Ітерації методу Ньютона
            while (Math.Abs(f(x)) > eps)
            {
                x = x - f(x) / df(x);
            }

            Console.WriteLine("\n Root ≈ {0}", x);
            Console.WriteLine("\n Press <ENTER>");
            Console.ReadLine();
        }
    }
}

