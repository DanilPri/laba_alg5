using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_alg5
{
    /// <summary>
    /// Класс для проверки ввода
    /// </summary>
    public static class Check
    {
        /// <summary>
        /// Функция для проверки ввода double
        /// </summary>
        /// <returns></returns>
        public static double CheckDouble()
        {
            double res;
            while (!double.TryParse(Console.ReadLine(), out res))
            {
                Console.Clear();
                Console.WriteLine("Ошибка ввода, попробуйте ещё раз");
            }
            return res;
        }
        /// <summary>
        /// Функция для проверки ввода int
        /// </summary>
        /// <returns></returns>
        public static int CheckInt() {
            int res1;
            while (!int.TryParse(Console.ReadLine(), out res1) || res1 <= 0)
            {
                Console.Clear();
                Console.WriteLine("Ошибка ввода, попробуйте ещё раз");
            }
            return res1;
        }
    }
}
