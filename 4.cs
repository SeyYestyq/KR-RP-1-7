using System;

class NumberGuesser
{
    // Структура для хранения статистики игры
    struct GameStats
    {
        public int TotalGames;
        public int SuccessfulGuesses;
        public int TotalQuestions;
        public int MinQuestions;
        public int MaxQuestions;

        public double AverageQuestions => TotalGames > 0 ? (double)TotalQuestions / TotalGames : 0;
        public double SuccessRate => TotalGames > 0 ? (double)SuccessfulGuesses / TotalGames * 100 : 0;
    }

    static GameStats stats = new GameStats { MinQuestions = int.MaxValue, MaxQuestions = 0 };

    // Основной метод угадывания числа (битовый метод)
    static int GuessNumberBitwise()
    {

        Console.WriteLine("       РЕЖИМ: БИТОВОЕ УГАДЫВАНИЕ            ");
        Console.WriteLine("╠╣");
        Console.WriteLine("  Загадайте число от 0 до 63                ");
        Console.WriteLine("  Отвечайте '1' (да) или '0' (нет)          ");


        int result = 0;
        int questionCount = 0;
        int[] masks = { 32, 16, 8, 4, 2, 1 };

        Console.WriteLine("Начинаю угадывать...\n");

        foreach (int mask in masks)
        {
            questionCount++;
            bool validAnswer = false;
            int answer = 0;

            while (!validAnswer)
            {
                Console.Write($" Вопрос {questionCount}: Ваше число >= {result + mask}? (1 - да / 0 - нет): ");
                string input = Console.ReadLine();

                if (input == "1" || input == "0")
                {
                    answer = int.Parse(input);
                    validAnswer = true;
                }
                else
                {
                    Console.WriteLine("     Пожалуйста, введите только '1' или '0'\n");
                }
            }

            if (answer == 1)
            {
                result |= mask; // Устанавливаем бит
                Console.WriteLine($"    Бит {GetBitPosition(mask)} установлен. Текущее число >= {result}\n");
            }
            else
            {
                Console.WriteLine($"    Бит {GetBitPosition(mask)} не установлен. Текущее число < {result + mask}\n");
            }
        }

        return result;
    }

    // Метод бинарного поиска (классический)
    static int GuessNumberBinarySearch()
    {
        Console.WriteLine("\n╔╗");
        Console.WriteLine("       РЕЖИМ: БИНАРНЫЙ ПОИСК                ");
        Console.WriteLine("╠╣");
        Console.WriteLine("  Загадайте число от 0 до 63                ");
        Console.WriteLine("  Отвечайте '1' (да) или '0' (нет)          ");
        Console.WriteLine("╚\n");

        int lower = 0;
        int upper = 63;
        int questionCount = 0;

        Console.WriteLine("Начинаю угадывать...\n");

        while (lower < upper)
        {
            questionCount++;
            int middle = (lower + upper) / 2;
            bool validAnswer = false;
            int answer = 0;

            while (!validAnswer)
            {
                Console.Write($" Вопрос {questionCount}: Ваше число > {middle}? (1 - да / 0 - нет): ");
                string input = Console.ReadLine();

                if (input == "1" || input == "0")
                {
                    answer = int.Parse(input);
                    validAnswer = true;
                }
                else
                {
                    Console.WriteLine("     Пожалуйста, введите только '1' или '0'\n");
                }
            }

            if (answer == 1)
            {
                lower = middle + 1;
                Console.WriteLine($"    Диапазон сужен: [{lower}, {upper}]\n");
            }
            else
            {
                upper = middle;
                Console.WriteLine($"    Диапазон сужен: [{lower}, {upper}]\n");
            }
        }

        return lower;
    }

    // Получение позиции бита
    static int GetBitPosition(int mask)
    {
        int position = 0;
        while (mask > 1)
        {
            mask >>= 1;
            position++;
        }
        return position;
    }

    // Отображение числа в двоичном виде
    static void ShowBinaryRepresentation(int number)
    {
        Console.WriteLine("\n╔╗");
        Console.WriteLine("       ДВОИЧНОЕ ПРЕДСТАВЛЕНИЕ               ");
        Console.WriteLine("╠╣");
        
        string binary = Convert.ToString(number, 2).PadLeft(6, '0');
        
        Console.WriteLine("                                                ");
        Console.WriteLine($"  Десятичное: {number,3}                            ");
        Console.WriteLine($"  Двоичное:   {binary[0]} {binary[1]} {binary[2]} {binary[3]} {binary[4]} {binary[5]}                       ");
        Console.WriteLine("              | | | | | |                       ");
        Console.WriteLine("              | | | | | └─ 2⁰ = 1               ");
        Console.WriteLine("              | | | | └─── 2¹ = 2               ");
        Console.WriteLine("              | | | └───── 2² = 4               ");
        Console.WriteLine("              | | └─────── 2³ = 8               ");
        Console.WriteLine("              | └───────── 2⁴ = 16              ");
        Console.WriteLine("              └─────────── 2⁵ = 32              ");
        Console.WriteLine("                                                ");
        
        // Вычисление суммы
        int sum = 0;
        string formula = "  Сумма: ";
        bool first = true;
        
        for (int i = 5; i >= 0; i--)
        {
            if (binary[5 - i] == '1')
            {
                int value = 1 << i;
                sum += value;
                if (!first) formula += " + ";
                formula += value.ToString();
                first = false;
            }
        }
        
        if (first) formula += "0";
        formula += $" = {sum}";
        
        // Дополняем пробелами до нужной длины
        while (formula.Length < 49)
            formula += " ";
        formula += "";
        
        Console.WriteLine(formula);
        Console.WriteLine("╚\n");
    }

    // Показать статистику
    static void ShowStatistics()
    {
        Console.WriteLine("\n╔╗");
        Console.WriteLine("           СТАТИСТИКА ИГР                   ");
        Console.WriteLine("╠╣");
        Console.WriteLine($"  Всего игр:          {stats.TotalGames,21}  ");
        Console.WriteLine($"  Успешных угадываний: {stats.SuccessfulGuesses,20}  ");
        Console.WriteLine($"  Процент успеха:     {stats.SuccessRate,18:F1}%  ");
        Console.WriteLine($"  Всего вопросов:     {stats.TotalQuestions,21}  ");
        Console.WriteLine($"  Среднее вопросов:   {stats.AverageQuestions,21:F1}  ");
        
        if (stats.TotalGames > 0)
        {
            Console.WriteLine($"  Минимум вопросов:   {stats.MinQuestions,21}  ");
            Console.WriteLine($"  Максимум вопросов:  {stats.MaxQuestions,21}  ");
        }
        
        Console.WriteLine("╚\n");
    }

    // Режим обучения
    static void TeachingMode()
    {

        Console.WriteLine("          РЕЖИМ ОБУЧЕНИЯ                    ");

        Console.WriteLine("  Я покажу, как работает битовый метод      ");


        Console.Write("Введите число от 0 до 63 для демонстрации: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number < 0 || number > 63)
        {
            Console.WriteLine(" Некорректное число!");
            return;
        }

        Console.WriteLine($"\nВы ввели число: {number}");
        ShowBinaryRepresentation(number);

        Console.WriteLine("Теперь смотрите, как программа задаёт вопросы:\n");

        int result = 0;
        int[] masks = { 32, 16, 8, 4, 2, 1 };
        int questionNum = 0;

        foreach (int mask in masks)
        {
            questionNum++;
            bool shouldBeYes = number >= (result + mask);
            
            Console.WriteLine($" Вопрос {questionNum}: Число >= {result + mask}?");
            Console.WriteLine($"   Правильный ответ: {(shouldBeYes ? "ДА (1)" : "НЕТ (0)")}");
            
            if (shouldBeYes)
            {
                result |= mask;
                Console.WriteLine($"    Устанавливаем бит {GetBitPosition(mask)}: {Convert.ToString(result, 2).PadLeft(6, '0')}");
            }
            else
            {
                Console.WriteLine($"    Бит {GetBitPosition(mask)} остаётся 0: {Convert.ToString(result, 2).PadLeft(6, '0')}");
            }
            
            Console.WriteLine($"   Текущее значение: {result}\n");
        }

        Console.WriteLine($" Результат: {result}");
        Console.WriteLine($" Совпадает с загаданным числом: {number == result}\n");
    }

    // Основная игра
    static void PlayGame(int mode)
    {
        int guessedNumber = 0;
        int questionCount = 0;

        if (mode == 1)
        {
            guessedNumber = GuessNumberBitwise();
            questionCount = 6; // Битовый метод всегда задаёт 6 вопросов
        }
        else
        {
            guessedNumber = GuessNumberBinarySearch();
            // Подсчёт вопросов происходит внутри метода
            questionCount = (int)Math.Ceiling(Math.Log(64, 2));
        }


        Console.WriteLine("            РЕЗУЛЬТАТ                       ");

        Console.WriteLine($"   Ваше число: {guessedNumber,26}  ");


        ShowBinaryRepresentation(guessedNumber);

        Console.Write("Я угадал правильно? (1 - да / 0 - нет): ");
        string confirmation = Console.ReadLine();

        stats.TotalGames++;
        stats.TotalQuestions += questionCount;
        
        if (stats.MinQuestions > questionCount)
            stats.MinQuestions = questionCount;
        if (stats.MaxQuestions < questionCount)
            stats.MaxQuestions = questionCount;

        if (confirmation == "1")
        {
            stats.SuccessfulGuesses++;
            Console.WriteLine("\n Ура! Я угадал ваше число!");
        }
        else
        {
            Console.WriteLine("\n Странно... Возможно, вы ошиблись в ответах.");
            Console.Write("Какое число вы загадали? ");
            if (int.TryParse(Console.ReadLine(), out int actualNumber))
            {
                Console.WriteLine($"\nВы загадали: {actualNumber}");
                Console.WriteLine($"Я получил: {guessedNumber}");
                ShowBinaryRepresentation(actualNumber);
            }
        }
    }

    static void Main()
    {

        Console.WriteLine("         ИГРА 'УГАДАЙ ЧИСЛО'                ");
        Console.WriteLine("         Диапазон: 0 - 63                   ");


        bool continueProgram = true;

        while (continueProgram)
        {
            Console.WriteLine("\n┌────────────────────────────────────────────────┐");
            Console.WriteLine("│              ГЛАВНОЕ МЕНЮ                  │");
            Console.WriteLine("├────────────────────────────────────────────────┤");
            Console.WriteLine("│  1 - Играть (битовый метод)                │");
            Console.WriteLine("│  2 - Играть (бинарный поиск)               │");
            Console.WriteLine("│  3 - Режим обучения                        │");
            Console.WriteLine("│  4 - Показать статистику                   │");
            Console.WriteLine("│  5 - Сбросить статистику                   │");
            Console.WriteLine("│  0 - Выход                                 │");
            Console.WriteLine("└────────────────────────────────────────────────┘");
            Console.Write("\nВыберите пункт меню: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("\n Некорректный ввод!\n");
                continue;
            }

            switch (choice)
            {
                case 1:
                    PlayGame(1);
                    break;

                case 2:
                    PlayGame(2);
                    break;

                case 3:
                    TeachingMode();
                    break;

                case 4:
                    ShowStatistics();
                    break;

                case 5:
                    stats = new GameStats { MinQuestions = int.MaxValue, MaxQuestions = 0 };
                    Console.WriteLine("\n Статистика сброшена!\n");
                    break;

                case 0:
                    continueProgram = false;
                    Console.WriteLine("\n");
                    Console.WriteLine("     Спасибо за игру! До встречи!           ");
                    Console.WriteLine("\n");
                    if (stats.TotalGames > 0)
                    {
                        ShowStatistics();
                    }
                    break;

                default:
                    Console.WriteLine("\n Выберите пункт от 0 до 5\n");
                    break;
            }

            if (continueProgram && choice != 0 && choice >= 1 && choice <= 3)
            {
                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}