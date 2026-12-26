namespace Task2_2
{
    class Program
    {
        /// Преобразует балл (0–100) в текстовую оценку
        static string GetGrade(double score)
        {
            // Проверка ОДЗ: балл должен быть в диапазоне [0; 100]
            if (score < 0 || score > 100)
                return null;

            // Выставление оценки по баллам
            if (score < 60)
                return "Неудовлетворительно";
            else if (score < 75)
                return "Удовлетворительно";
            else if (score < 90)
                return "Хорошо";
            else
                return "Отлично";
        }

        static string GetGradeSwitch(double score)
        {
            return score switch
            {
                < 0 or > 100 => null,
                < 60 => "Неудовлетворительно",
                < 75 => "Удовлетворительно",
                < 90 => "Хорошо",
                _ => "Отлично"
            };
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Диапазоны:");
            Console.WriteLine("  0–59   — Неудовлетворительно");
            Console.WriteLine("  60–74  — Удовлетворительно");
            Console.WriteLine("  75–89  — Хорошо");
            Console.WriteLine("  90–100 — Отлично\n");

            double score;

            // Ввод с проверкой
            while (true)
            {
                Console.Write("Введите балл студента (0–100): ");
                string input = Console.ReadLine();

                if (!double.TryParse(input, out score))
                {
                    Console.WriteLine("Введите число.\n");
                    continue;
                }

                // Проверка диапозона: балл не может быть отрицательным и не может превышать 100
                if (score < 0 || score > 100)
                {
                    Console.WriteLine($"Ошибка: балл {score} вне допустимого диапазона [0; 100].\n");
                    continue;
                }

                break;
            }

            // Получаем оценку (демонстрируем оба варианта)
            string grade = GetGrade(score);
            string gradeSwitch = GetGradeSwitch(score);

            Console.WriteLine($"Оценка: {grade}");
        }
    }
}
