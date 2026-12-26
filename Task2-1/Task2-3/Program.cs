namespace Task2_3
{
    class Program
    {
        /// Вычисляет время, за которое путник прошёл первую половину всего пути.
        /// Возвращает -1, если исходные данные некорректны.
        static double TimeToHalfWay(double t1, double v1, double t2, double v2, double t3, double v3)
        {
            // Проверка физического смысла: время и скорость не могут быть отрицательными
            if (t1 < 0 || t2 < 0 || t3 < 0 || v1 < 0 || v2 < 0 || v3 < 0)
                return -1;

            // Проверка переполнения: слишком большие значения
            const double MAX = 1e12;
            if (t1 > MAX || t2 > MAX || t3 > MAX || v1 > MAX || v2 > MAX || v3 > MAX)
                return -1;

            // Вычисление пройденных расстояний на каждом участке
            double s1 = t1 * v1;
            double s2 = t2 * v2;
            double s3 = t3 * v3;

            // Проверка переполнения при умножении
            if (double.IsInfinity(s1) || double.IsInfinity(s2) || double.IsInfinity(s3))
                return -1;

            double totalDistance = s1 + s2 + s3;

            // Проверка: путь должен быть положительным (иначе половина пути = 0)
            if (totalDistance <= 0)
                return -1;

            double halfDistance = totalDistance / 2.0;

            // Сложное логическое условие: если первая половина пути укладывается в первый участок
            if (s1 >= halfDistance && s1 > 0)
            {
                // Время до половины пути = половина расстояния / скорость v1. Деление на ноль проверяем отдельно
                if (v1 == 0)
                    return -1;
                return halfDistance / v1;
            }
            // Если первая половина пути достигается на втором участке
            else if (s1 + s2 >= halfDistance && s2 > 0 && v2 > 0)
            {
                double remaining = halfDistance - s1;
                return t1 + remaining / v2;
            }
            // Если первая половина пути достигается на третьем участке
            else if (v3 > 0)
            {
                double remaining = halfDistance - s1 - s2;
                return t1 + t2 + remaining / v3;
            }

            // Если ни одно условие не сработало (например, все скорости 0)
            return -1;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Время до привала (первая половина пути)\n");

            // Ввод данных с проверкой
            double t1, v1, t2, v2, t3, v3;

            Console.Write("Введите время t1 (часы): ");
            if (!double.TryParse(Console.ReadLine(), out t1))
            {
                Console.WriteLine("Введите число.");
                return;
            }

            Console.Write("Введите скорость v1 (км/ч): ");
            if (!double.TryParse(Console.ReadLine(), out v1))
            {
                Console.WriteLine("Введите число.");
                return;
            }

            Console.Write("Введите время t2 (часы): ");
            if (!double.TryParse(Console.ReadLine(), out t2))
            {
                Console.WriteLine("Введите число.");
                return;
            }

            Console.Write("Введите скорость v2 (км/ч): ");
            if (!double.TryParse(Console.ReadLine(), out v2))
            {
                Console.WriteLine("Введите число.");
                return;
            }

            Console.Write("Введите время t3 (часы): ");
            if (!double.TryParse(Console.ReadLine(), out t3))
            {
                Console.WriteLine("Введите число.");
                return;
            }
            
            Console.Write("Введите скорость v3 (км/ч): ");
            if (!double.TryParse(Console.ReadLine(), out v3))
            {
                Console.WriteLine("Введите число.");
                return;
            }

            // Вычисление
            double result = TimeToHalfWay(t1, v1, t2, v2, t3, v3);

            if (result < 0)
            {
                Console.WriteLine("\nИсходные данные некорректны (отрицательные значения, деление на ноль или переполнение).");
            }
            else
            {
                Console.WriteLine($"\nВремя до привала: {result:F3} ч");
            }

        }
    }
}
