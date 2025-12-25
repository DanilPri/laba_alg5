using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_alg5
{
    /// <summary>
    /// Класс игры поиск сокровищ
    /// </summary>
    public class GameTreasure
    {
        private const int size = 10;
        private const char trap = '3';
        private const char treasure = '2';
        private const char open = '1';
        private const char close = '0';
        private char[,] startArr = new char[10, 10];
        private bool[,] revealed = new bool[10, 10];
        private int treasuresFound = 0;
        private int totalTreasures = 10;
        private bool gameOver = false;
        private void Initialization()
        {
            Random rnd = new Random();
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    startArr[i, j] = close;
                }
            }
            int x = 0;
            while (x < 5)
            {
                int trap1 = rnd.Next(0, 9);
                int trap2 = rnd.Next(0, 9);
                if (startArr[trap1, trap2] == close)
                {
                    startArr[trap1, trap2] = trap;
                    x++;
                }
            }
            int y = 0;
            while (y < 10)
            {
                int treasure1 = rnd.Next(0, 9);
                int treasure2 = rnd.Next(0, 9);
                if (startArr[treasure1, treasure2] == close)
                {
                    startArr[treasure1, treasure2] = treasure;
                    y++;
                }
            }
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (startArr[i, j] == close)
                        startArr[i, j] = open;
                }
            }
        }
        private void Display()
        {
            Console.Write("  ");
            for (char c = 'A'; c < 'A' + 10; c++)
            {
                Console.Write($" {c}");
            }
            Console.WriteLine();
            for (int i = 0; i < size; i++)
            {
                Console.Write($"{i + 1,2} ");
                for (int j = 0; j < size; j++)
                {
                    if (revealed[i, j])
                    {
                        Console.Write(startArr[i, j] + " ");
                    }
                    else
                    {
                        Console.Write(0 + " ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("0 - неизвестно, 1 - открытое, 2 - сокровище, 3 - ловушка");
            Console.WriteLine();
        }
        private void Gameplay()
        {
            while (true)
            {
                Console.Write("Введите координаты (например, A3): ");
                string input = Console.ReadLine();

                if (СorrectInput(input, out int row, out int col))
                {
                    if (revealed[row, col])
                    {
                        Console.WriteLine("Эта клетка уже исследована! Выберите другую.");
                        continue;
                    }
                    RevealCell(row, col);
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный формат координат! Используйте формат A3.");
                }
            }
        }
        private static bool СorrectInput(string input, out int row, out int col)
        {
            row = -1;
            col = -1;

            if (string.IsNullOrEmpty(input) || input.Length < 2)
                return false;

            char colChar = input[0];
            if (colChar < 'A' || colChar >= 'A' + 10)
                return false;

            if (!int.TryParse(input.Substring(1), out int rowNumber))
                return false;

            if (rowNumber < 1 || rowNumber > 10)
                return false;

            col = colChar - 'A';
            row = rowNumber - 1;
            return true;
        }
        private void RevealCell(int row, int col)
        {
            revealed[row, col] = true;
            char cell = startArr[row, col];

            switch (cell)
            {
                case treasure:
                    treasuresFound++;
                    Console.WriteLine($"Вы нашли сокровище! Всего найдено: {treasuresFound}/{totalTreasures}");
                    break;
                case trap:
                    Console.WriteLine("Вы попали в ловушку! Игра окончена.");
                    gameOver = true;
                    break;
                default:
                    Console.WriteLine("Эта клетка пуста!");
                    break;
            }

            if (!gameOver)
            {
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        private void CheckWin()
        {

            if (treasuresFound >= totalTreasures)
            {
                Console.Clear();
                Display();
                Console.WriteLine("ПОЗДРАВЛЯЕМ! Вы нашли все сокровища!");
                gameOver = true;
            }

            if (gameOver)
            {
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        public void Play()
        {
            Console.Clear();
            Initialization();
            while (!gameOver)
            {
                Display();
                Gameplay();
                CheckWin();
            }
        }
        /// <summary>
        /// Реализация игры
        /// </summary>
        public static void Game()
        {
            GameTreasure game = new GameTreasure();
            game.Play();
        }
    }
}
