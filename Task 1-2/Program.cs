using System;
using System.Globalization;

namespace Task_1_2
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // Ввод данных пользователем
            Console.Write("Введите вес в граммах (m): ");
            string input = Console.ReadLine();

            // Проверка корректности ввода
            if (!double.TryParse(input, NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double grams))
            {
                Console.WriteLine("Введите вес в граммах");
                return;
            }

            if (grams < 0)
            {
                Console.WriteLine("Вес не может быть отрицательным");
                return;
            }

            // Вычисление результата по формуле
            const double ouncesPerGram = 28.3;
            double ounces = grams / ouncesPerGram;

            // Вывод результата
            Console.WriteLine();
            Console.WriteLine($"Вес в граммах : {grams:F3} г");
            Console.WriteLine($"Вес в унциях  : {ounces:F4} унции");
        }
    }
}