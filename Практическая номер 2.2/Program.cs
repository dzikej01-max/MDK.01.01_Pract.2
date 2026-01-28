using System;
namespace ConsoleApplication2
{
    class Program_10
    {
        static void Main()
        {
            Console.Write("Введите число (А): ");
            int A = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите число (B): ");
            int B = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите число (C): ");
            int C = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите число (D): ");
            int D = Convert.ToInt32(Console.ReadLine());

            int result = 0;
            if (A % 2 == 0)
            {
                Console.WriteLine($"A = {A}");
            }
            // Console.WriteLine($"A = {A}");
            if (B % 2 == 0) ;
            {
                Console.WriteLine($"B = {B}");
            }
            // Console.WriteLine($"B = {B}"); 
            if (C % 2 == 0) ;
            {
                Console.WriteLine($"C = {C}");
            }
            //  Console.WriteLine($"C = {C}");
            if (D % 2 == 0) ;
            {
                Console.WriteLine($"D = {D}");
            }
            // Console.WriteLine($"D = {D}"); 

        }
    }
}
