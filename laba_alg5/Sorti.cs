using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_alg5
{
    /// <summary>
    /// Класс для заполнения массива и его сортировок
    /// </summary>
    public class Sorti
    {
        private int _n;
        private int[] _arr;
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Sorti()
        {
            _n = 10;
            _arr = new int[_n];
            Creature(_arr, _n);
        }
        /// <summary>
        /// конструктор с параметром
        /// </summary>
        /// <param name="n"></param>
        public Sorti(int n)
        {
            _n = n;
            _arr = new int[_n];
            Creature(_arr, _n);
        }
        /// <summary>
        /// Инициализация массива
        /// </summary>
        /// <returns></returns>
        public int[] GetArray()
        {
            return _arr;
        }
        /// <summary>
        /// Инициализация длины массива
        /// </summary>
        /// <returns></returns>
        public int GetLength()
        {
            return _n;
        }
        /// <summary>
        /// Создание массива
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="n"></param>
        /// <returns></returns>

        public static int[] Creature(int[] arr, int n)
        {
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                arr[i] = rnd.Next(-10, 10);
            }
            return arr;
        }
        /// <summary>
        /// Клонирование массива
        /// </summary>
        /// <param name="arr"></param>
        /// <returns></returns>
        public static int[] Clone(int[] arr)
        {
            int[] arr1 = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                arr1[i] = arr[i];
            }
            return arr1;
        }
        /// <summary>
        /// Вывод массива
        /// </summary>
        /// <param name="arr"></param>
        public static void Output(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.Write("Длина массива больше 10, вывести массив не получится");
            }
            else
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i] + " ");
                }
            }
        }
        /// <summary>
        /// Сортировка Шелла
        /// </summary>
        /// <param name="arr"></param>
        public static void Shell(int[] arr)
        {
            for (int step = arr.Length / 2; step > 0; step /= 2)
            {
                for (int j = step; j < arr.Length; j++)
                {
                    for (int i = j - step; i >= 0 && arr[i] > arr[i + step]; i -= step)
                    {
                        int x;
                        x = arr[i];
                        arr[i] = arr[i + step];
                        arr[i + step] = x;
                    }
                }
            }
        }
        /// <summary>
        /// Сортировка вставками
        /// </summary>
        /// <param name="arr1"></param>
        public static void Сhoice(int[] arr1)
        {
            for (int i = 0; i < arr1.Length; i++)
            {
                int min = arr1[i];
                for (int j = 0; j < arr1.Length; j++)
                {
                    if (arr1[j] > min)
                    {
                        int x;
                        x = arr1[i];
                        arr1[i] = arr1[j];
                        arr1[j] = x;
                    }
                }
            }
        }

    }
}
