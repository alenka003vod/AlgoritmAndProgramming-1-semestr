using System;
using System.Globalization;

namespace Task_1_3
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // Ввод напряжения
            Console.Write("Введите напряжение U (В): ");
            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double U) || U < 0)
            {
                Console.WriteLine("Число должно быть неотрицательным");
                return;
            }

            // Ввод силы тока
            Console.Write("Введите силу тока I (А): ");
            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double I) || I < 0)
            {
                Console.WriteLine("Число должно быть неотрицательным");
                return;
            }

            // Ввод времени и выбор единиц измерения
            Console.WriteLine();
            Console.WriteLine("В каких единицах задано время?");
            Console.WriteLine("  1 - секунды (с)");
            Console.WriteLine("  2 - минуты (мин)");
            Console.WriteLine("  3 - часы (ч)");
            Console.Write("Ваш выбор (1/2/3): ");
            string unitChoice = Console.ReadLine();

            double multiplier;
            string unitName;

            switch (unitChoice)
            {
                case "1":
                    multiplier = 1.0;
                    unitName = "с";
                    break;
                case "2":
                    multiplier = 60.0;
                    unitName = "мин";
                    break;
                case "3":
                    multiplier = 3600.0;
                    unitName = "ч";
                    break;
                default:
                    Console.WriteLine("Неверный выбор единиц измерения!");
                    return;
            }

            Console.Write($"Введите время t ({unitName}): ");
            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double t) || t < 0)
            {
                Console.WriteLine("Ошибка: время должно быть неотрицательным числом!");
                return;
            }

            // Перевод времени в секунды
            double tSeconds = t * multiplier;

            // Вычисление мощности и работы
            double power = U * I;              // P = U * I, Вт
            double work = power * tSeconds;    // A = P * t, Дж

            // Вывод результата
            Console.WriteLine();
            Console.WriteLine($"Напряжение U        : {U:F3} В");
            Console.WriteLine($"Сила тока I         : {I:F3} А");
            Console.WriteLine($"Время t             : {t:F3} {unitName} = {tSeconds:F3} с");
            Console.WriteLine($"Мощность P = U * I  : {power:F3} Вт");
            Console.WriteLine($"Работа A = P * t    : {work:F3} Дж");
            Console.WriteLine($"Расчёт: A = {U:F3} * {I:F3} * {tSeconds:F3} = {work:F3} Дж");
            Console.WriteLine($"В килоджоулях       : {work / 1000.0:F4} кДж");
        }
    }
}