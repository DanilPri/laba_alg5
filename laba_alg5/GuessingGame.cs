using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_alg5
{
    /// <summary>
    /// Класс для игры угадайка
    /// </summary>
    static class GuessingGame
    {
        /// <summary>
        /// Реализация игры угадайка
        /// </summary>
        public static void Guess()
        {
            Console.Clear();
            bool flag3 = true;
            while (flag3)
            {
                const double PI = Math.PI;
                const double E = Math.E;
                Console.Write("Введите a:");
                double a = Check.CheckDouble();
                Console.Clear();
                Console.Write("Введите b:");
                double b = Check.CheckDouble();
                if (Math.Cos(a) <= 0 || Math.Sin(a) <= -b || b! <= -1)
                {
                    Console.Clear();
                    Console.WriteLine("Цифры не попали в ОДЗ, попробуйте ещё раз");
                }
                else
                {
                    flag3 = false;
                    double f = Function(a, b);
                    game(f);
                }
            }
            Console.ReadKey();
            Console.Clear();
        }
        private static double Function(double a, double b)
        {
            double f = Math.Round(Math.Log(Math.Sqrt(b + Math.Sin(a)) / Math.Pow(Math.Cos(a), 3), b), 2);
            return f;
        }
        private static void game(double f)
        {
            int count = 0;
            Console.Clear();
            while (count < 3)
            {
                Console.WriteLine("Введите ответ");
                double f1 = Check.CheckDouble();
                if (f == f1)
                {
                    Console.Clear();
                    Console.WriteLine("Вы победили!");
                    count = 3;
                }
                else
                {
                    count++;
                    Console.Clear();
                    Console.WriteLine($"Ошибка, попыток осталось:{3 - count} ");
                    if (count == 3)
                    {
                        Console.WriteLine("Правильный ответ:" + f);
                    }
                }
            }
        }
    }
}
