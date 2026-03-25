using System;

namespace practic3
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите значение ε (положительное число): ");
            double epsilon;
            while (!double.TryParse(Console.ReadLine(), out epsilon) || epsilon <= 0)
            {
                Console.Write("Ошибка! Введите положительное число: ");
            }

            double a_prev2 = 1; 
            double a_prev1 = 2; 
            double a_current = 0;

            Console.WriteLine("\na1 = 1");
            Console.WriteLine("a2 = 2");

            int n = 2; 
            bool found = false;

            while (!found)
            {
                n++;
                a_current = (a_prev1 + a_prev2) / 2;

                Console.WriteLine($"a{n} = {a_current:F8}");

                if (Math.Abs(a_current - a_prev1) < epsilon)
                {
                    found = true;
                    Console.WriteLine($"\nНаименьший номер n = {n}, при котором |a_n - a_{{n-1}}| < {epsilon}");
                }

                a_prev2 = a_prev1;
                a_prev1 = a_current;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}