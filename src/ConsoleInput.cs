using System;
using System.Globalization;

namespace TrpoLab
{
    // Ввод данных с консоли с проверкой корректности (см. листинг 7.4)
    static class ConsoleInput
    {
        // Считывает строку; при завершении потока ввода выходит из программы
        private static string ReadLine()
        {
            string line = Console.ReadLine();
            if (line == null)
            {
                Environment.Exit(0);
            }
            return line.Trim();
        }

        // Непустая строка
        public static string ReadString(string prompt)
        {
            string value;
            do
            {
                Console.Write(prompt);
                value = ReadLine();
                if (value == "")
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (value == "");
            return value;
        }

        // Строка, которую можно оставить пустой
        public static string ReadOptionalString(string prompt)
        {
            Console.Write(prompt);
            return ReadLine();
        }

        // Целое число из диапазона [min, max]
        public static int ReadInt(string prompt, int min, int max)
        {
            int result = 0;
            bool correctInput = false;
            do
            {
                Console.Write(prompt);
                correctInput = int.TryParse(ReadLine(), out result) &&
                    result >= min && result <= max;
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод" +
                        " (допустимо число от " + min + " до " + max + ")");
                }
            }
            while (!correctInput);
            return result;
        }

        // Положительное вещественное число (допускается запятая)
        public static double ReadPositiveDouble(string prompt)
        {
            double result = 0;
            bool correctInput = false;
            do
            {
                Console.Write(prompt);
                string text = ReadLine().Replace(',', '.');
                correctInput = double.TryParse(text, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out result) && result > 0;
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод" +
                        " (нужно положительное число)");
                }
            }
            while (!correctInput);
            return result;
        }

        // Дата в формате дд.мм.гггг
        public static DateTime ReadDate(string prompt)
        {
            DateTime result;
            bool correctInput = false;
            do
            {
                Console.Write(prompt);
                correctInput = DateTime.TryParseExact(ReadLine(),
                    "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out result);
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод" +
                        " (формат: дд.мм.гггг)");
                }
            }
            while (!correctInput);
            return result;
        }

        // Состояние автомобиля
        public static CarCondition ReadCondition(string prompt)
        {
            Console.WriteLine(prompt);
            Console.WriteLine("  1 - исправен");
            Console.WriteLine("  2 - неисправен");
            Console.WriteLine("  3 - на ремонте");
            int choice = ReadInt("> ", 1, 3);
            switch (choice)
            {
                case 1: return CarCondition.Serviceable;
                case 2: return CarCondition.Faulty;
                default: return CarCondition.UnderRepair;
            }
        }

        // Ожидание нажатия Ввод
        public static void Pause()
        {
            Console.Write("\r\nНажмите \"Ввод\" для продолжения");
            ReadLine();
        }
    }
}
