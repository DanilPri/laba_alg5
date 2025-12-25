using laba_alg5;
using System.Diagnostics;

namespace laba_alg5
{
    internal class Program
    {
        static void Author()
        {
            Console.Clear();
            Console.WriteLine("Присяжнюк Даниил Сергеевич 6103");
            Console.ReadKey();
            Console.Clear();
        }
        static bool Exit(bool flag1)
        {
            Console.Clear();
            Console.WriteLine("Вы действительно хотите выйти из программы?");
            Console.WriteLine("Если да, то нажмите д");
            Console.WriteLine("Если нет, то нажмите н");
            bool flag2 = true;
            while (flag2)
            {
                string exit = Console.ReadLine();
                if (exit != "д" && exit != "н")
                {
                    Console.Clear();
                    Console.WriteLine("Ошибка ввода, попробуйте ещё раз");
                }
                else
                {
                    flag2 = false;
                }

                switch (exit)
                {
                    case "д":
                        flag1 = false;
                        break;
                    case "н":
                        Console.Clear();
                        break;
                }
            }
            return flag1;
        }


        static void Main(string[] args)
        {
            bool flag1 = true;
            while (flag1)
            {
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массивов");
                Console.WriteLine("4. Игра");
                Console.WriteLine("5. Выход");
                string n = Console.ReadLine();
                switch (n)
                {
                    case "1":
                        GuessingGame.Guess();
                        break;
                    case "2":
                        Author();
                        break;
                    case "3":
                        Sorti arr;
                        Console.Clear();
                        Console.WriteLine("Конструктор будет с параметрами");
                        Console.WriteLine("д/н");
                        string dn = Console.ReadLine();
                        if (dn == "д")
                        {
                            Console.Clear();
                            Console.WriteLine("Введите длину массива");
                            arr = new Sorti(Check.CheckInt());
                        }
                        else
                        {
                            arr = new Sorti();
                        }
                        Console.Clear();
                        int[] arr1 = Sorti.Clone(arr.GetArray());
                        Sorti.Output(arr.GetArray());
                        var stopwatch1 = Stopwatch.StartNew();
                        Sorti.Shell(arr.GetArray());
                        stopwatch1.Stop();
                        var stopwatch2 = Stopwatch.StartNew();
                        Sorti.Сhoice(arr1);
                        stopwatch2.Stop();
                        if (arr.GetLength() < 11)
                        {
                            Console.WriteLine();
                            Sorti.Output(arr.GetArray());
                        }
                        Console.WriteLine();
                        Console.WriteLine($"Время сортировки Шелла: {stopwatch1.ElapsedMilliseconds} мс");
                        Console.WriteLine($"Время сортировки выбором: {stopwatch2.ElapsedMilliseconds} мс");
                        if (stopwatch1.ElapsedMilliseconds > stopwatch2.ElapsedMilliseconds)
                        {
                            Console.WriteLine($"Сортировка выбором быстрее на {stopwatch1.ElapsedMilliseconds - stopwatch2.ElapsedMilliseconds} мс");
                        }
                        else if (stopwatch2.ElapsedMilliseconds > stopwatch1.ElapsedMilliseconds)
                        {
                            Console.WriteLine($"Сортировка Шелла быстрее на {stopwatch2.ElapsedMilliseconds - stopwatch1.ElapsedMilliseconds} мс");
                        }
                        else
                        {
                            Console.WriteLine("Время выполнения сортировок одинаково");
                        }
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case "4":
                        GameTreasure game = new GameTreasure();
                        game.Play();
                        break;
                    case "5":
                        flag1 = Exit(flag1);
                        break;
                    default:
                        Console.Clear();
                        break;
                }
            }
        }
    }
}
