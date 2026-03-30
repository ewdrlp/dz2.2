using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз2._2
{
    internal static class ConsoleHelp
    {
        public static int GetIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                {
                    if (value >= min && value <= max)
                        return value;
                    Console.WriteLine($"Число должно быть от {min} до {max}");
                }
                else
                {
                    Console.WriteLine("Введите целое число");
                }
            }
        }
        public static char GetShelf(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.ToUpper();

                if (input == "A" || input == "B")
                    return input[0];

                Console.WriteLine("Введите A или B");
            }
        }
        public static string GetNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Название не может быть пустым.");
            }
        }
        public static int GetMenuChoice(int maxOption)
        {
            while (true)
            {
                Console.Write($"Ваш выбор (1-{maxOption}): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= maxOption)
                    return choice;

                Console.WriteLine($"Введите число от 1 до {maxOption}.");
            }
        }
        public static int ShowMenuAndGetChoice()
        {
            Console.WriteLine("\n Меню:");
            Console.WriteLine("1 - Положить товар");
            Console.WriteLine("2 - Забрать товар");
            Console.WriteLine("3 - Перенести товар");
            Console.WriteLine("4 - Показать журналы");
            Console.WriteLine("5 - Выход");
            return GetMenuChoice(5);
        }
    }
}
