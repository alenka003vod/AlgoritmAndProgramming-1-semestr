namespace Task2_1
{
    enum Figure
    {
        Trapezoid = 1,
        Circle = 2
    }

    class Program
    {
        /// Вычисляет площадь трапеции по её основаниям и высоте по формуле S = (a + b) / 2 * h
        static double TrapezoidArea(double a, double b, double h)
        {
            return (a + b) / 2 * h;
        }

        /// Вычисляет площадь круга по радиусу по формуле S = PI * r^2
        static double CircleArea(double r)
        {
            /// Повторяет запрос, пока пользователь не введёт корректное
            return Math.PI * r * r;
        }

        static double ReadPositiveDouble(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (double.TryParse(input, out value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("Введите неотрицательное число.");
            }
        }

        /// Считывает выбор фигуры.
        /// Повторяет запрос, пока пользователь не введёт 1 или 2.
        static Figure ReadFigureChoice()
        {
            while (true)
            {
                Console.WriteLine("Выберите, что вычислить:");
                Console.WriteLine($"{(int)Figure.Trapezoid} - площадь трапеции по основаниям и высоте");
                Console.WriteLine($"{(int)Figure.Circle} - площадь круга по радиусу");
                Console.Write("Ваш выбор: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) &&
                    (choice == (int)Figure.Trapezoid || choice == (int)Figure.Circle))
                {
                    return (Figure)choice;
                }
                Console.WriteLine("Введите 1 или 2.\n");
            }
        }

        /// Обрабатывает выбор пользователя: запрашивает нужные данные и выводит результат вычисления площади
        static void ProcessFigure(Figure figure)
        {
            if (figure == Figure.Trapezoid)
            {
                double a = ReadPositiveDouble("Введите длину первого основания a: ");
                double b = ReadPositiveDouble("Введите длину второго основания b: ");
                double h = ReadPositiveDouble("Введите высоту h: ");

                double area = TrapezoidArea(a, b, h);
                Console.WriteLine($"\nПлощадь трапеции: S = ({a} + {b}) / 2 * {h} = {area:F3}");
            }
            else
            {
                double r = ReadPositiveDouble("Введите радиус круга r: ");

                double area = CircleArea(r);
                Console.WriteLine($"\nПлощадь круга: S = PI * {r}^2 = {area:F3}");
            }
        }

        static void Main(string[] args)
        {

            Figure figure = ReadFigureChoice();
            ProcessFigure(figure);
        }
    }
}