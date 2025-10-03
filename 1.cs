using System;

class Program
{
    // Функция для вычисления факториала
    static double Factorial(int n)
    {
        if (n == 0 || n == 1) return 1;
        double result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

    // Функция для вычисления n-го члена ряда Маклорена для e^x
    // a_n = x^n / n!
    static double GetNthTerm(double x, int n)
    {
        return Math.Pow(x, n) / Factorial(n);
    }

    // Оптимизированная версия вычисления n-го члена через предыдущий член
    // a_n = a_(n-1) * x / n
    static double GetNthTermOptimized(double x, int n, double prevTerm)
    {
        if (n == 0) return 1;
        return prevTerm * x / n;
    }

    // Функция для вычисления суммы ряда с заданной точностью
    static (double sum, int terms) CalculateSeries(double x, double epsilon)
    {
        double sum = 0;
        double term = 1; // Первый член ряда (при n=0)
        int n = 0;
        
        // Суммируем члены ряда, пока их абсолютное значение больше точности
        while (Math.Abs(term) > epsilon)
        {
            sum += term;
            n++;
            // Оптимизированное вычисление следующего члена
            term = term * x / n;
        }
        
        return (sum, n);
    }

    // Функция для сравнения результата со стандартной функцией
    static double StandardFunction(double x)
    {
        return Math.Exp(x); // e^x
    }

    static void Main()
    {

        Console.WriteLine("  Вычисление функции e^x через ряд");
        Console.WriteLine("  Маклорена: e^x = Σ(x^n / n!)");


        try
        {
            // Ввод значения x
            Console.Write("Введите значение x: ");
            string inputX = Console.ReadLine();
            if (!double.TryParse(inputX, out double x))
            {
                Console.WriteLine("Ошибка: введено некорректное значение x");
                return;
            }

            // Вычисление с заданной точностью
            Console.Write("\nВведите точность ε (должна быть < 0.01): ");
            string inputEpsilon = Console.ReadLine();
            if (!double.TryParse(inputEpsilon, out double epsilon))
            {
                Console.WriteLine("Ошибка: введено некорректное значение точности");
                return;
            }

            // Проверка точности
            if (epsilon >= 0.01)
            {
                Console.WriteLine("Ошибка: точность должна быть меньше 0.01");
                return;
            }

            if (epsilon <= 0)
            {
                Console.WriteLine("Ошибка: точность должна быть положительным числом");
                return;
            }

            // Вычисление через ряд
            Console.WriteLine("\n Вычисление с заданной точностью ");
            var (result, termsUsed) = CalculateSeries(x, epsilon);
            double standardResult = StandardFunction(x);
            double error = Math.Abs(result - standardResult);

            Console.WriteLine($"Значение функции (ряд):      {result:F10}");
            Console.WriteLine($"Значение функции (Math.Exp): {standardResult:F10}");
            Console.WriteLine($"Количество использованных членов: {termsUsed}");
            Console.WriteLine($"Погрешность: {error:E5}");

            // Вычисление n-го члена ряда
            Console.Write("\n Вычисление n-го члена ряда ");
            Console.Write("\nВведите номер члена ряда n (n >= 0): ");
            string inputN = Console.ReadLine();
            if (!int.TryParse(inputN, out int n) || n < 0)
            {
                Console.WriteLine("Ошибка: введено некорректное значение n (должно быть неотрицательным целым числом)");
                return;
            }

            double nthTerm = GetNthTerm(x, n);
            Console.WriteLine($"\nЗначение {n}-го члена ряда: {nthTerm:E10}");
            Console.WriteLine($"Формула: a_{n} = x^{n} / {n}! = {x}^{n} / {Factorial(n)}");

            // Дополнительная информация
            Console.WriteLine("\n Первые несколько членов ряда ");
            int displayTerms = Math.Min(10, termsUsed + 2);
            for (int i = 0; i < displayTerms; i++)
            {
                double term = GetNthTerm(x, i);
                Console.WriteLine($"a_{i} = {term,15:E5}");
            }

            
            Console.WriteLine("Программа завершена успешно");
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка выполнения: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}