using System;

class Program
{
    // Структура для представления дроби
    struct Fraction
    {
        public int Numerator;    // Числитель
        public int Denominator;  // Знаменатель

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю!");
            }

            Numerator = numerator;
            Denominator = denominator;
        }

        // Вывод дроби в виде строки
        public override string ToString()
        {
            if (Denominator == 1)
                return Numerator.ToString();
            
            if (Numerator == 0)
                return "0";
            
            return $"{Numerator}/{Denominator}";
        }
    }

    // Метод для нахождения НОД (алгоритм Евклида)
    static int FindGCD(int a, int b)
    {
        // Работаем с абсолютными значениями
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    // Метод для нахождения НОК
    static int FindLCM(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        
        if (a == 0 || b == 0)
            return 0;
        
        return (a / FindGCD(a, b)) * b;
    }

    // Сокращение дроби
    static Fraction ReduceFraction(Fraction fraction)
    {
        if (fraction.Numerator == 0)
        {
            return new Fraction(0, 1);
        }

        int gcd = FindGCD(fraction.Numerator, fraction.Denominator);
        int numerator = fraction.Numerator / gcd;
        int denominator = fraction.Denominator / gcd;

        // Переносим знак в числитель
        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        return new Fraction(numerator, denominator);
    }

    // Преобразование дроби к десятичному виду
    static double ToDecimal(Fraction fraction)
    {
        return (double)fraction.Numerator / fraction.Denominator;
    }

    // Сложение дробей
    static Fraction AddFractions(Fraction f1, Fraction f2)
    {
        int lcm = FindLCM(f1.Denominator, f2.Denominator);
        int num1 = f1.Numerator * (lcm / f1.Denominator);
        int num2 = f2.Numerator * (lcm / f2.Denominator);
        
        return ReduceFraction(new Fraction(num1 + num2, lcm));
    }

    // Вычитание дробей
    static Fraction SubtractFractions(Fraction f1, Fraction f2)
    {
        int lcm = FindLCM(f1.Denominator, f2.Denominator);
        int num1 = f1.Numerator * (lcm / f1.Denominator);
        int num2 = f2.Numerator * (lcm / f2.Denominator);
        
        return ReduceFraction(new Fraction(num1 - num2, lcm));
    }

    // Умножение дробей
    static Fraction MultiplyFractions(Fraction f1, Fraction f2)
    {
        return ReduceFraction(new Fraction(
            f1.Numerator * f2.Numerator,
            f1.Denominator * f2.Denominator
        ));
    }

    // Деление дробей
    static Fraction DivideFractions(Fraction f1, Fraction f2)
    {
        if (f2.Numerator == 0)
        {
            throw new DivideByZeroException("Нельзя делить на ноль!");
        }
        
        return ReduceFraction(new Fraction(
            f1.Numerator * f2.Denominator,
            f1.Denominator * f2.Numerator
        ));
    }

    // Красивый вывод процесса сокращения
    static void PrintReductionProcess(Fraction original)
    {

        Console.WriteLine("         ПРОЦЕСС СОКРАЩЕНИЯ ДРОБИ           ");

        
        Console.WriteLine($"  Исходная дробь: {original.ToString(),22}  ");
        
        if (original.Numerator == 0)
        {
            Console.WriteLine("  Числитель равен 0, дробь = 0              ");
            Console.WriteLine("  Результат: 0/1 = 0                        ");

            return;
        }

        int gcd = FindGCD(original.Numerator, original.Denominator);
        Console.WriteLine($"  НОД({Math.Abs(original.Numerator)}, {Math.Abs(original.Denominator)}) = {gcd,25}  ");
        
        Fraction reduced = ReduceFraction(original);
        
        Console.WriteLine("                                                ");
        Console.WriteLine($"  {original.Numerator,6}   ÷ {gcd}   {reduced.Numerator,20}  ");
        Console.WriteLine($"  ──────     ──── = ────────────────────  ");
        Console.WriteLine($"  {original.Denominator,6}   ÷ {gcd}   {reduced.Denominator,20}  ");
        Console.WriteLine("                                                ");
        
        if (gcd == 1)
        {
            Console.WriteLine("   Дробь уже несократима!                  ");
        }
        else
        {
            Console.WriteLine($"   Дробь сокращена в {gcd} раз(а)             ");
        }
        
        Console.WriteLine("                                                ");
        Console.WriteLine($"  Результат: {reduced.ToString(),27}  ");
        Console.WriteLine($"  Десятичное значение: {ToDecimal(reduced),16:F6}  ");

    }

    // Ввод дроби с валидацией
    static Fraction InputFraction(string prompt)
    {
        Console.WriteLine(prompt);
        
        Console.Write("  Числитель (M): ");
        if (!int.TryParse(Console.ReadLine(), out int numerator))
        {
            throw new FormatException("Некорректный ввод числителя!");
        }

        Console.Write("  Знаменатель (N): ");
        if (!int.TryParse(Console.ReadLine(), out int denominator))
        {
            throw new FormatException("Некорректный ввод знаменателя!");
        }

        if (denominator == 0)
        {
            throw new ArgumentException("Знаменатель не может быть равен нулю!");
        }

        return new Fraction(numerator, denominator);
    }

    // Режим 1: Сокращение одной дроби
    static void ReduceSingleFraction()
    {
        try
        {
            Fraction fraction = InputFraction("Введите дробь:");
            PrintReductionProcess(fraction);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Ошибка: {ex.Message}\n");
        }
    }

    // Режим 2: Операции с двумя дробями
    static void PerformFractionOperations()
    {
        try
        {
            Fraction f1 = InputFraction("\nВведите первую дробь:");
            Fraction f2 = InputFraction("\nВведите вторую дробь:");

            f1 = ReduceFraction(f1);
            f2 = ReduceFraction(f2);

  
            Console.WriteLine("       ОПЕРАЦИИ С ДРОБЯМИ                   ");

            Console.WriteLine($"  Первая дробь:  {f1.ToString(),23}  ");
            Console.WriteLine($"  Вторая дробь:  {f2.ToString(),23}  ");
  

            Fraction sum = AddFractions(f1, f2);
            Console.WriteLine($"  Сложение:      {f1} + {f2} = {sum,-10}  ");

            Fraction diff = SubtractFractions(f1, f2);
            Console.WriteLine($"  Вычитание:     {f1} - {f2} = {diff,-10}  ");

            Fraction prod = MultiplyFractions(f1, f2);
            Console.WriteLine($"  Умножение:     {f1} × {f2} = {prod,-10}  ");

            if (f2.Numerator != 0)
            {
                Fraction quot = DivideFractions(f1, f2);
                Console.WriteLine($"  Деление:       {f1} ÷ {f2} = {quot,-10}  ");
            }
            else
            {
                Console.WriteLine("  Деление:       невозможно (делитель = 0)  ");
            }


        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n Ошибка: {ex.Message}\n");
        }
    }

    // Режим 3: Примеры
    static void ShowExamples()
    {
        Console.WriteLine("\nПРИМЕРЫ\n");

        Fraction[] examples = {
            new Fraction(12, 18),
            new Fraction(5, 7),
            new Fraction(48, 64),
            new Fraction(-15, 25),
            new Fraction(0, 10),
            new Fraction(100, 1),
            new Fraction(-18, -24)
        };

        foreach (var example in examples)
        {
            PrintReductionProcess(example);
        }
    }

    static void Main()
    {

        Console.WriteLine("      ПРОГРАММА СОКРАЩЕНИЯ ДРОБЕЙ           ");


        bool continueProgram = true;

        while (continueProgram)
        {
            Console.WriteLine("Выберите режим работы:");
            Console.WriteLine("1 - Сократить дробь");
            Console.WriteLine("2 - Операции с дробями (+, -, ×, ÷)");
            Console.WriteLine("3 - Показать примеры");
            Console.WriteLine("4 - Информация о НОД и НОК");
            Console.WriteLine("0 - Выход");
            Console.Write("\nВаш выбор: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("\n Ошибка: введите число от 0 до 4\n");
                continue;
            }

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    ReduceSingleFraction();
                    break;

                case 2:
                    PerformFractionOperations();
                    break;

                case 3:
                    ShowExamples();
                    break;

                case 4:
                    ShowGCDLCMInfo();
                    break;

                case 0:
                    continueProgram = false;

                    Console.WriteLine("     Программа завершена. До свидания!      ");

                    break;

                default:
                    Console.WriteLine(" Ошибка: выберите пункт от 0 до 4\n");
                    break;
            }

            if (continueProgram && choice != 0)
            {
                Console.WriteLine("Нажмите Enter для продолжения...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }

    static void ShowGCDLCMInfo()
    {
        Console.Write("Введите первое число: ");
        if (!int.TryParse(Console.ReadLine(), out int a))
        {
            Console.WriteLine(" Некорректный ввод!");
            return;
        }

        Console.Write("Введите второе число: ");
        if (!int.TryParse(Console.ReadLine(), out int b))
        {
            Console.WriteLine(" Некорректный ввод!");
            return;
        }

        int gcd = FindGCD(a, b);
        int lcm = FindLCM(a, b);


        Console.WriteLine("         ИНФОРМАЦИЯ О ЧИСЛАХ                ");

        Console.WriteLine($"  Числа: {Math.Abs(a),10} и {Math.Abs(b),-10}          ");
        Console.WriteLine($"  НОД (наибольший общий делитель): {gcd,8}  ");
        Console.WriteLine($"  НОК (наименьшее общее кратное):  {lcm,8}  ");

    }
}