using System;
namespace ConsoleApplication1
{
    class Program_7
    {
        static void Main()
        {
            Console.Write("Введите х: ");
            double x = Convert.ToDouble(Console.ReadLine());

            double result = 0;
            if (x > 3) result = 1.2 * (x * x) - 3 * x - 9;
            else result = (12.1) / (2 * (x * x) + 1);

            Console.WriteLine($"При х = {x}");
            Console.WriteLine($"Результат = {result}");
        }
    }
}