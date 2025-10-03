using System;

class LaboratoryExperiment
{
    // Структура для хранения данных одного часа эксперимента
    struct HourData
    {
        public int Hour;
        public int BacteriaStart;      // Бактерии в начале часа
        public int BacteriaAfterGrowth; // После размножения
        public int BacteriaEnd;         // После действия антибиотика
        public int KilledBacteria;      // Убито антибиотиком
        public int AntibioticPower;     // Мощность антибиотика
    }

    // Константы эксперимента
    private const int GROWTH_RATE = 2;           // Размножение в 2 раза
    private const int ANTIBIOTIC_INITIAL = 10;   // Начальная мощность одной капли
    private const int ANTIBIOTIC_DECAY = 1;      // Уменьшение мощности в час

    // Проведение эксперимента
    static void RunExperiment(int initialBacteria, int antibioticDrops)
    {

        Console.WriteLine("           НАЧАЛО ЛАБОРАТОРНОГО ЭКСПЕРИМЕНТА            ");

        Console.WriteLine($"  Начальное количество бактерий:  {initialBacteria,17}  ");
        Console.WriteLine($"  Количество капель антибиотика:  {antibioticDrops,17}  ");
        Console.WriteLine($"  Начальная мощность антибиотика: {antibioticDrops * ANTIBIOTIC_INITIAL,17}  ");


        int bacteria = initialBacteria;
        int antibioticPower = antibioticDrops * ANTIBIOTIC_INITIAL;
        int hour = 0;
        int maxHours = 100; // Защита от бесконечного цикла

        HourData[] experimentData = new HourData[maxHours];
        int dataCount = 0;

        Console.WriteLine("┌──────┬─────────────┬─────────────┬─────────────┬──────────┬──────────┐");
        Console.WriteLine("│ Час  │  Начало     │  Размнож.   │  После АБ   │  Убито   │ Мощность │");
        Console.WriteLine("│      │  часа       │  (×2)       │  (конец)    │  АБ      │   АБ     │");
        Console.WriteLine("├──────┼─────────────┼─────────────┼─────────────┼──────────┼──────────┤");

        // Цикл эксперимента
        while (antibioticPower > 0 && bacteria > 0 && hour < maxHours)
        {
            hour++;

            HourData data = new HourData();
            data.Hour = hour;
            data.BacteriaStart = bacteria;

            // 1. Бактерии размножаются (удваиваются)
            bacteria *= GROWTH_RATE;
            data.BacteriaAfterGrowth = bacteria;

            // 2. Действие антибиотика
            int killed = Math.Min(bacteria, antibioticPower);
            bacteria -= killed;
            data.KilledBacteria = killed;
            data.BacteriaEnd = bacteria;
            data.AntibioticPower = antibioticPower;

            // Вывод данных часа
            Console.WriteLine($"│ {hour,4} │ {data.BacteriaStart,11} │ {data.BacteriaAfterGrowth,11} │ {data.BacteriaEnd,11} │ {killed,8} │ {antibioticPower,8} │");

            // Сохранение данных
            if (dataCount < maxHours)
            {
                experimentData[dataCount] = data;
                dataCount++;
            }

            // 3. Уменьшение мощности антибиотика
            antibioticPower -= antibioticDrops;
            if (antibioticPower < 0) antibioticPower = 0;

            // Проверка условий завершения
            if (bacteria <= 0)
            {
                bacteria = 0;
                Console.WriteLine("└──────┴─────────────┴─────────────┴─────────────┴──────────┴──────────┘");
                Console.WriteLine("\n ВСЕ БАКТЕРИИ УНИЧТОЖЕНЫ! Эксперимент успешен!\n");
                break;
            }

            if (antibioticPower <= 0)
            {
                Console.WriteLine("└──────┴─────────────┴─────────────┴─────────────┴──────────┴──────────┘");
                Console.WriteLine("\n  АНТИБИОТИК ПЕРЕСТАЛ ДЕЙСТВОВАТЬ!\n");
                break;
            }
        }

        // Вывод итогов
        PrintSummary(initialBacteria, antibioticDrops, bacteria, hour, experimentData, dataCount);
    }

    // Вывод итогового отчета
    static void PrintSummary(int initialBacteria, int antibioticDrops, int finalBacteria, 
                            int totalHours, HourData[] data, int dataCount)
    {

        Console.WriteLine("              ИТОГОВЫЙ ОТЧЕТ ЭКСПЕРИМЕНТА               ");

        Console.WriteLine($"  Продолжительность эксперимента:  {totalHours,20} ч.  ");
        Console.WriteLine($"  Начальное количество бактерий:   {initialBacteria,20}    ");
        Console.WriteLine($"  Конечное количество бактерий:    {finalBacteria,20}    ");

        // Вычисление статистики
        int totalKilled = 0;
        int maxBacteria = initialBacteria;
        int minBacteria = initialBacteria;
        int hourOfMax = 0;
        int hourOfMin = 0;

        for (int i = 0; i < dataCount; i++)
        {
            totalKilled += data[i].KilledBacteria;
            if (data[i].BacteriaEnd > maxBacteria)
            {
                maxBacteria = data[i].BacteriaEnd;
                hourOfMax = data[i].Hour;
            }
            if (data[i].BacteriaEnd < minBacteria)
            {
                minBacteria = data[i].BacteriaEnd;
                hourOfMin = data[i].Hour;
            }
        }

        Console.WriteLine($"  Всего убито бактерий:            {totalKilled,20}    ");
        
        if (finalBacteria == 0)
        {
            Console.WriteLine("  Результат:  Все бактерии уничтожены             ");
        }
        else
        {
            int increase = finalBacteria - initialBacteria;
            double percentChange = ((double)(finalBacteria - initialBacteria) / initialBacteria) * 100;
            Console.WriteLine($"  Изменение количества:            {(increase >= 0 ? "+" : "")}{increase,20}    ");
            Console.WriteLine($"  Процент изменения:               {percentChange,17:F2}%   ");
        }

        Console.WriteLine($"  Максимум бактерий:               {maxBacteria,20}    ");
        Console.WriteLine($"  (достигнут в час {hourOfMax})                                  ");
        Console.WriteLine($"  Минимум бактерий:                {minBacteria,20}    ");
        Console.WriteLine($"  (достигнут в час {hourOfMin})                                  ");


        // Анализ результата
        AnalyzeResult(initialBacteria, antibioticDrops, finalBacteria);
    }

    // Анализ результата эксперимента
    static void AnalyzeResult(int initial, int drops, int final)
    {

        Console.WriteLine("                  НАУЧНЫЙ АНАЛИЗ                        ");


        if (final == 0)
        {
            Console.WriteLine("   Антибиотик был ЭФФЕКТИВЕН                           ");
            Console.WriteLine("  Все бактерии были успешно уничтожены.                ");
            Console.WriteLine("  Дозировка антибиотика была достаточной.              ");
        }
        else if (final < initial)
        {
            Console.WriteLine("   Антибиотик был ЧАСТИЧНО эффективен                 ");
            Console.WriteLine("  Количество бактерий уменьшилось, но не до нуля.      ");
            Console.WriteLine("  Рекомендуется увеличить дозу антибиотика.            ");
        }
        else if (final == initial)
        {
            Console.WriteLine("   Антибиотик НЕ подействовал                         ");
            Console.WriteLine("  Количество бактерий осталось на прежнем уровне.      ");
            Console.WriteLine("  Требуется значительно увеличить дозу.                ");
        }
        else
        {
            Console.WriteLine("   Антибиотик был НЕЭФФЕКТИВЕН                        ");
            Console.WriteLine("  Бактерии продолжили размножаться.                    ");
            double multiplier = (double)final / initial;
            Console.WriteLine($"  Увеличение в {multiplier:F2} раз.                                ");
            Console.WriteLine("  Рекомендуется изменить тип или дозу антибиотика.     ");
        }


    }

    // Режим предсказания исхода
    static void PredictOutcome(int bacteria, int drops)
    {

        Console.WriteLine("              ПРЕДСКАЗАНИЕ ИСХОДА                       ");


        // Упрощенный расчет для предсказания
        int power = drops * ANTIBIOTIC_INITIAL;
        int hours = 0;
        int tempBacteria = bacteria;

        while (power > 0 && hours < 100)
        {
            hours++;
            tempBacteria = tempBacteria * 2 - power;
            power -= drops;
            if (tempBacteria <= 0) break;
        }

        if (tempBacteria <= 0)
        {
            Console.WriteLine($"  ✓Прогноз: ВСЕ БАКТЕРИИ БУДУТ УНИЧТОЖЕНЫ             ");
            Console.WriteLine($"  Ожидаемое время: ~{hours} часов                          ");
        }
        else
        {
            Console.WriteLine($"   Прогноз: БАКТЕРИИ ВЫЖИВУТ                          ");
            Console.WriteLine($"  Ожидаемое количество: ~{tempBacteria} бактерий              ");
            Console.WriteLine($"  Рекомендуется увеличить дозу минимум до              ");
            
            // Расчет минимальной дозы
            int minDrops = CalculateMinimumDose(bacteria);
            Console.WriteLine($"  {minDrops} капель для гарантированного эффекта.             ");
        }


    }

    // Расчет минимальной дозы для уничтожения
    static int CalculateMinimumDose(int bacteria)
    {
        for (int drops = 1; drops <= 1000; drops++)
        {
            int power = drops * ANTIBIOTIC_INITIAL;
            int tempBacteria = bacteria;
            int hours = 0;

            while (power > 0 && hours < 100)
            {
                hours++;
                tempBacteria = tempBacteria * 2 - power;
                power -= drops;
                if (tempBacteria <= 0) return drops;
            }
        }
        return -1; // Не найдено
    }

    // Режим множественных экспериментов
    static void RunMultipleExperiments()
    {
        Console.Write("\nВведите количество бактерий: ");
        if (!int.TryParse(Console.ReadLine(), out int bacteria) || bacteria <= 0)
        {
            Console.WriteLine("❌ Некорректное значение!");
            return;
        }

        Console.WriteLine("        ТЕСТИРОВАНИЕ РАЗЛИЧНЫХ ДОЗ АНТИБИОТИКА          ");

        Console.WriteLine("│ Капли │  Часов  │ Результат (бактерий)  │   Исход        │");
        Console.WriteLine("├───────┼─────────┼───────────────────────┼────────────────┤");

        for (int drops = 1; drops <= 10; drops++)
        {
            int power = drops * ANTIBIOTIC_INITIAL;
            int tempBacteria = bacteria;
            int hours = 0;

            while (power > 0 && tempBacteria > 0 && hours < 100)
            {
                hours++;
                tempBacteria = tempBacteria * 2 - power;
                power -= drops;
                if (tempBacteria < 0) tempBacteria = 0;
            }

            string outcome = tempBacteria == 0 ? " Уничтожены" : " Выжили";
            Console.WriteLine($"│  {drops,4}  │   {hours,4}  │       {tempBacteria,10}      │ {outcome,-14} │");
        }

        Console.WriteLine("└───────┴─────────┴───────────────────────┴────────────────┘\n");
    }

    static void Main()
    {

        Console.WriteLine("              ЛАБОРАТОРНЫЙ ЭКСПЕРИМЕНТ                  ");
        Console.WriteLine("         Исследование действия антибиотика              ");


        bool continueProgram = true;

        while (continueProgram)
        {
            Console.WriteLine("\n┌────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│                    ГЛАВНОЕ МЕНЮ                        │");
            Console.WriteLine("├────────────────────────────────────────────────────────────┤");
            Console.WriteLine("│  1 - Провести эксперимент                              │");
            Console.WriteLine("│  2 - Предсказать исход                                 │");
            Console.WriteLine("│  3 - Тестирование различных доз                        │");
            Console.WriteLine("│  4 - Информация об эксперименте                        │");
            Console.WriteLine("│  0 - Выход                                             │");
            Console.WriteLine("└────────────────────────────────────────────────────────────┘");
            Console.Write("\nВыберите пункт меню: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("\n❌ Некорректный ввод!\n");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("\nВведите начальное количество бактерий (N): ");
                    if (!int.TryParse(Console.ReadLine(), out int bacteria) || bacteria <= 0)
                    {
                        Console.WriteLine("❌ Некорректное значение!");
                        break;
                    }

                    Console.Write("Введите количество капель антибиотика (X): ");
                    if (!int.TryParse(Console.ReadLine(), out int drops) || drops <= 0)
                    {
                        Console.WriteLine("❌ Некорректное значение!");
                        break;
                    }

                    RunExperiment(bacteria, drops);
                    break;

                case 2:
                    Console.Write("\nВведите количество бактерий (N): ");
                    if (!int.TryParse(Console.ReadLine(), out int bact) || bact <= 0)
                    {
                        Console.WriteLine(" Некорректное значение!");
                        break;
                    }

                    Console.Write("Введите количество капель антибиотика (X): ");
                    if (!int.TryParse(Console.ReadLine(), out int dr) || dr <= 0)
                    {
                        Console.WriteLine(" Некорректное значение!");
                        break;
                    }

                    PredictOutcome(bact, dr);
                    break;

                case 3:
                    RunMultipleExperiments();
                    break;

                case 4:
                    ShowInfo();
                    break;

                case 0:
                    continueProgram = false;

                    Console.WriteLine("        Эксперимент завершен. До новых встреч!         ");

                    break;

                default:
                    Console.WriteLine("\n❌ Выберите пункт от 0 до 4\n");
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

    static void ShowInfo()
    {

        Console.WriteLine("           ИНФОРМАЦИЯ ОБ ЭКСПЕРИМЕНТЕ                   ");

        Console.WriteLine("  УСЛОВИЯ ЭКСПЕРИМЕНТА:                                 ");
        Console.WriteLine("  • Бактерии размножаются в 2 раза каждый час           ");
        Console.WriteLine("  • Одна капля антибиотика убивает 10 бактерий/час      ");
        Console.WriteLine("  • Эффективность антибиотика снижается на 1 в час      ");
        Console.WriteLine("                                                            ");
        Console.WriteLine("  ПОРЯДОК ДЕЙСТВИЙ В КАЖДОМ ЧАСЕ:                       ");
        Console.WriteLine("  1. Бактерии удваиваются (размножение)                 ");
        Console.WriteLine("  2. Антибиотик убивает бактерий                        ");
        Console.WriteLine("  3. Мощность антибиотика уменьшается                   ");
        Console.WriteLine("                                                            ");
        Console.WriteLine("  УСЛОВИЯ ЗАВЕРШЕНИЯ:                                   ");
        Console.WriteLine("   Все бактерии уничтожены (успех)                     ");
        Console.WriteLine("   Антибиотик перестал действовать (неудача)           ");

    }
}