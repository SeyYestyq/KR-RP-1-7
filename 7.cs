using System;

class MarsColonization
{
    // Структура для хранения результата размещения
    struct PlacementResult
    {
        public int MaxProtection;
        public int ModulesPerRow;
        public int ModulesPerColumn;
        public int TotalModules;
        public bool IsRotated;
        public int ModuleWidth;
        public int ModuleHeight;
        public int UsedWidth;
        public int UsedHeight;
    }

    // Основная функция расчета
    static PlacementResult CalculatePlacement(int n, int a, int b, int h, int w)
    {
        PlacementResult result = new PlacementResult();
        
        // Проверяем возможность размещения без защиты
        if (!CanPlaceModules(n, a, b, h, w, 0, out bool rotated, out int rows, out int cols))
        {
            result.MaxProtection = -1;
            return result;
        }

        // Бинарный поиск максимальной толщины защиты
        int left = 0;
        int right = Math.Min(h, w) / 2;
        int maxD = 0;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            if (CanPlaceModules(n, a, b, h, w, mid, out rotated, out rows, out cols))
            {
                maxD = mid;
                result.MaxProtection = mid;
                result.ModulesPerRow = cols;
                result.ModulesPerColumn = rows;
                result.TotalModules = rows * cols;
                result.IsRotated = rotated;
                
                if (rotated)
                {
                    result.ModuleWidth = b + 2 * mid;
                    result.ModuleHeight = a + 2 * mid;
                }
                else
                {
                    result.ModuleWidth = a + 2 * mid;
                    result.ModuleHeight = b + 2 * mid;
                }
                
                result.UsedWidth = cols * result.ModuleWidth;
                result.UsedHeight = rows * result.ModuleHeight;
                
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return result;
    }

    // Проверка возможности размещения модулей
    static bool CanPlaceModules(int n, int a, int b, int h, int w, int d, 
                                out bool rotated, out int rows, out int cols)
    {
        int aWithD = a + 2 * d;
        int bWithD = b + 2 * d;

        // Проверяем обычную ориентацию
        if (CanFit(n, aWithD, bWithD, h, w, out rows, out cols))
        {
            rotated = false;
            return true;
        }

        // Проверяем повернутую ориентацию
        if (CanFit(n, bWithD, aWithD, h, w, out rows, out cols))
        {
            rotated = true;
            return true;
        }

        rotated = false;
        rows = 0;
        cols = 0;
        return false;
    }

    // Проверка возможности размещения с заданными размерами
    static bool CanFit(int n, int moduleH, int moduleW, int fieldH, int fieldW, 
                       out int rows, out int cols)
    {
        if (moduleH > fieldH || moduleW > fieldW)
        {
            rows = 0;
            cols = 0;
            return false;
        }

        rows = fieldH / moduleH;
        cols = fieldW / moduleW;
        return rows * cols >= n;
    }

    // Визуализация размещения модулей (упрощенная ASCII-графика)
    static void VisualizeLayout(PlacementResult result, int fieldH, int fieldW, int n)
    {
        if (result.MaxProtection < 0)
        {
            Console.WriteLine("Визуализация невозможна - модули не помещаются.");
            return;
        }

        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              СХЕМА РАЗМЕЩЕНИЯ МОДУЛЕЙ                  ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

        // Рисуем схему (максимум 60 символов в ширину, 20 в высоту)
        int displayWidth = Math.Min(60, fieldW / 2);
        int displayHeight = Math.Min(20, fieldH / 2);
        
        double scaleW = (double)fieldW / displayWidth;
        double scaleH = (double)fieldH / displayHeight;

        char[,] field = new char[displayHeight, displayWidth];
        
        // Заполняем пустым пространством
        for (int i = 0; i < displayHeight; i++)
            for (int j = 0; j < displayWidth; j++)
                field[i, j] = '·';

        // Размещаем модули
        int placedModules = 0;
        for (int row = 0; row < result.ModulesPerColumn && placedModules < n; row++)
        {
            for (int col = 0; col < result.ModulesPerRow && placedModules < n; col++)
            {
                int startX = (int)(col * result.ModuleWidth / scaleW);
                int startY = (int)(row * result.ModuleHeight / scaleH);
                int endX = (int)((col + 1) * result.ModuleWidth / scaleW);
                int endY = (int)((row + 1) * result.ModuleHeight / scaleH);

                // Рисуем модуль
                for (int y = startY; y < endY && y < displayHeight; y++)
                {
                    for (int x = startX; x < endX && x < displayWidth; x++)
                    {
                        field[y, x] = '█';
                    }
                }
                placedModules++;
            }
        }

        // Выводим поле
        Console.WriteLine("┌" + new string('─', displayWidth) + "┐");
        for (int i = 0; i < displayHeight; i++)
        {
            Console.Write("│");
            for (int j = 0; j < displayWidth; j++)
            {
                Console.Write(field[i, j]);
            }
            Console.WriteLine("│");
        }
        Console.WriteLine("└" + new string('─', displayWidth) + "┘");
        
        Console.WriteLine($"\nЛегенда: █ - модуль, · - свободное пространство");
        Console.WriteLine($"Масштаб: 1 символ = {scaleW:F1}×{scaleH:F1} метров");
    }

    // Подробный отчет о размещении
    static void PrintDetailedReport(int n, int a, int b, int h, int w, PlacementResult result)
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║           ОТЧЕТ О РАЗМЕЩЕНИИ МОДУЛЕЙ                   ║");
        Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  ИСХОДНЫЕ ДАННЫЕ:                                      ║");
        Console.WriteLine($"║  Количество модулей:              {n,21}    ║");
        Console.WriteLine($"║  Размер модуля (без защиты):      {a,10} × {b,-10}м   ║");
        Console.WriteLine($"║  Площадь одного модуля:           {a * b,21} м²  ║");
        Console.WriteLine($"║  Размер поля:                     {h,10} × {w,-10}м   ║");
        Console.WriteLine($"║  Площадь поля:                    {h * w,21} м²  ║");
        Console.WriteLine("║                                                            ║");

        if (result.MaxProtection < 0)
        {
            Console.WriteLine("║   РАЗМЕЩЕНИЕ НЕВОЗМОЖНО!                             ║");
            Console.WriteLine("║                                                            ║");
            Console.WriteLine("║  Причина: Даже без защитного слоя модули не            ║");
            Console.WriteLine("║  помещаются на поле заданного размера.                 ║");
            Console.WriteLine("║                                                            ║");
            
            // Рекомендации
            int minFieldSize = (int)Math.Ceiling(Math.Sqrt(n * a * b));
            Console.WriteLine("║  РЕКОМЕНДАЦИИ:                                         ║");
            Console.WriteLine($"║  Минимальная площадь поля:    ~{n * a * b,10} м²          ║");
            Console.WriteLine($"║  Рекомендуемый размер поля:   ~{minFieldSize}×{minFieldSize} м           ║");
        }
        else
        {
            Console.WriteLine("║   РЕШЕНИЕ НАЙДЕНО!                                    ║");
            Console.WriteLine("║                                                            ║");
            Console.WriteLine("║  РЕЗУЛЬТАТЫ РАЗМЕЩЕНИЯ:                                ║");
            Console.WriteLine($"║  Максимальная толщина защиты: {result.MaxProtection,21} м   ║");
            Console.WriteLine($"║  Размер модуля с защитой:     {result.ModuleWidth,10} × {result.ModuleHeight,-10}м   ║");
            Console.WriteLine($"║  Площадь модуля с защитой:    {result.ModuleWidth * result.ModuleHeight,21} м²  ║");
            Console.WriteLine($"║  Ориентация модулей:          {(result.IsRotated ? "повернутая" : "обычная"),-21}  ║");
            Console.WriteLine("║                                                            ║");
            Console.WriteLine("║  КОНФИГУРАЦИЯ СЕТКИ:                                   ║");
            Console.WriteLine($"║  Модулей в ряду (ширина):     {result.ModulesPerRow,21}    ║");
            Console.WriteLine($"║  Модулей в столбце (высота):  {result.ModulesPerColumn,21}    ║");
            Console.WriteLine($"║  Всего мест на поле:          {result.TotalModules,21}    ║");
            Console.WriteLine($"║  Требуется модулей:           {n,21}    ║");
            Console.WriteLine($"║  Свободных мест:              {result.TotalModules - n,21}    ║");
            Console.WriteLine("║                                                            ║");
            Console.WriteLine("║  ИСПОЛЬЗОВАНИЕ ПРОСТРАНСТВА:                           ║");
            Console.WriteLine($"║  Использовано ширины:         {result.UsedWidth,10} из {w,-10}м   ║");
            Console.WriteLine($"║  Использовано высоты:         {result.UsedHeight,10} из {h,-10}м   ║");
            Console.WriteLine($"║  Свободно по ширине:          {w - result.UsedWidth,21} м   ║");
            Console.WriteLine($"║  Свободно по высоте:          {h - result.UsedHeight,21} м   ║");
            
            double usedArea = result.UsedWidth * result.UsedHeight;
            double totalArea = h * w;
            double efficiency = (usedArea / totalArea) * 100;
            
            Console.WriteLine($"║  Коэффициент заполнения:      {efficiency,20:F2}%  ║");
            Console.WriteLine("║                                                            ║");
            
            // Анализ защиты
            int protectionArea = result.ModuleWidth * result.ModuleHeight - a * b;
            double protectionPercent = ((double)protectionArea / (a * b)) * 100;
            
            Console.WriteLine("║  АНАЛИЗ ЗАЩИТЫ:                                        ║");
            Console.WriteLine($"║  Площадь защиты на модуль:    {protectionArea,21} м²  ║");
            Console.WriteLine($"║  Увеличение площади:          {protectionPercent,20:F2}%  ║");
            Console.WriteLine($"║  Общая площадь защиты:        {protectionArea * n,21} м²  ║");
        }
        
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
    }

    // Режим подбора параметров
    static void OptimizationMode()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         РЕЖИМ ОПТИМИЗАЦИИ ПАРАМЕТРОВ                   ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

        Console.Write("Введите количество модулей (n): ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine(" Некорректное значение!");
            return;
        }

        Console.Write("Введите размеры модуля a×b (через пробел): ");
        string[] input = Console.ReadLine().Split();
        if (input.Length != 2 || !int.TryParse(input[0], out int a) || 
            !int.TryParse(input[1], out int b) || a <= 0 || b <= 0)
        {
            Console.WriteLine(" Некорректные размеры!");
            return;
        }

        Console.WriteLine("\n═══ ПОДБОР ОПТИМАЛЬНОГО РАЗМЕРА ПОЛЯ ═══\n");
        Console.WriteLine("┌──────────┬──────────┬────────────┬──────────────┐");
        Console.WriteLine("│  Поле    │ Защита   │ Модулей    │ Заполнение   │");
        Console.WriteLine("│  (h×w)   │ (метров) │ помещается │      (%)     │");
        Console.WriteLine("├──────────┼──────────┼────────────┼──────────────┤");

        // Тестируем разные размеры полей
        for (int size = 10; size <= 100; size += 10)
        {
            for (int ratio = 1; ratio <= 2; ratio++)
            {
                int h = size * ratio;
                int w = size;
                
                PlacementResult result = CalculatePlacement(n, a, b, h, w);
                
                if (result.MaxProtection >= 0)
                {
                    double efficiency = ((double)result.UsedWidth * result.UsedHeight / (h * w)) * 100;
                    Console.WriteLine($"│ {h,4}×{w,-4} │   {result.MaxProtection,4}   │    {result.TotalModules,4}    │    {efficiency,6:F2}    │");
                }
            }
        }
        
        Console.WriteLine("└──────────┴──────────┴────────────┴──────────────┘\n");
    }

    // Режим сравнения вариантов
    static void ComparisonMode()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║       СРАВНЕНИЕ РАЗЛИЧНЫХ КОНФИГУРАЦИЙ                 ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

        Console.Write("Введите количество модулей (n): ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine(" Некорректное значение!");
            return;
        }

        Console.Write("Введите размер поля h×w (через пробел): ");
        string[] input = Console.ReadLine().Split();
        if (input.Length != 2 || !int.TryParse(input[0], out int h) || 
            !int.TryParse(input[1], out int w) || h <= 0 || w <= 0)
        {
            Console.WriteLine(" Некорректные размеры!");
            return;
        }

        Console.WriteLine("\n═══ СРАВНЕНИЕ РАЗМЕРОВ МОДУЛЕЙ ═══\n");
        Console.WriteLine("┌──────────┬──────────┬────────────┬──────────────┐");
        Console.WriteLine("│ Модуль   │ Защита   │ Сетка      │ Ориентация   │");
        Console.WriteLine("│  (a×b)   │ (метров) │  (ряд×кол) │              │");
        Console.WriteLine("├──────────┼──────────┼────────────┼──────────────┤");

        // Тестируем разные размеры модулей
        for (int a = 5; a <= 20; a += 5)
        {
            for (int b = 5; b <= 20; b += 5)
            {
                PlacementResult result = CalculatePlacement(n, a, b, h, w);
                
                if (result.MaxProtection >= 0)
                {
                    string orientation = result.IsRotated ? "повернута" : "обычная";
                    Console.WriteLine($"│ {a,4}×{b,-4} │   {result.MaxProtection,4}   │   {result.ModulesPerRow,2}×{result.ModulesPerColumn,-3}   │  {orientation,-10}  │");
                }
                else
                {
                    Console.WriteLine($"│ {a,4}×{b,-4} │    ---   │    ---     │     ---      │");
                }
            }
        }
        
        Console.WriteLine("└──────────┴──────────┴────────────┴──────────────┘\n");
    }

    static void Main()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              КОЛОНИЗАЦИЯ МАРСА                         ║");
        Console.WriteLine("║        Расчет размещения исследовательских модулей     ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");

        bool continueProgram = true;

        while (continueProgram)
        {
            Console.WriteLine("\n┌────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│                    ГЛАВНОЕ МЕНЮ                        │");
            Console.WriteLine("├────────────────────────────────────────────────────────────┤");
            Console.WriteLine("│  1 - Рассчитать размещение модулей                     │");
            Console.WriteLine("│  2 - Режим оптимизации (подбор размера поля)           │");
            Console.WriteLine("│  3 - Сравнение конфигураций                            │");
            Console.WriteLine("│  4 - Информация о задаче                               │");
            Console.WriteLine("│  0 - Выход                                             │");
            Console.WriteLine("└────────────────────────────────────────────────────────────┘");
            Console.Write("\nВыберите пункт меню: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("\n Некорректный ввод!\n");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine();
                    Console.Write("Введите количество модулей (n): ");
                    if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
                    {
                        Console.WriteLine(" Некорректное значение!");
                        break;
                    }

                    Console.Write("Введите размеры модуля a×b (через пробел): ");
                    string[] moduleInput = Console.ReadLine().Split();
                    if (moduleInput.Length != 2 || !int.TryParse(moduleInput[0], out int a) || 
                        !int.TryParse(moduleInput[1], out int b) || a <= 0 || b <= 0)
                    {
                        Console.WriteLine(" Некорректные размеры!");
                        break;
                    }

                    Console.Write("Введите размеры поля h×w (через пробел): ");
                    string[] fieldInput = Console.ReadLine().Split();
                    if (fieldInput.Length != 2 || !int.TryParse(fieldInput[0], out int h) || 
                        !int.TryParse(fieldInput[1], out int w) || h <= 0 || w <= 0)
                    {
                        Console.WriteLine(" Некорректные размеры!");
                        break;
                    }

                    PlacementResult result = CalculatePlacement(n, a, b, h, w);
                    PrintDetailedReport(n, a, b, h, w, result);
                    VisualizeLayout(result, h, w, n);
                    break;

                case 2:
                    OptimizationMode();
                    break;

                case 3:
                    ComparisonMode();
                    break;

                case 4:
                    ShowInfo();
                    break;

                case 0:
                    continueProgram = false;
                    Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║        Миссия завершена. Удачи на Марсе!              ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
                    break;

                default:
                    Console.WriteLine("\n Выберите пункт от 0 до 4\n");
                    break;
            }

            if (continueProgram && choice != 0)
            {
                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }

    static void ShowInfo()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              ИНФОРМАЦИЯ О ЗАДАЧЕ                       ║");
        Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  ОПИСАНИЕ:                                             ║");
        Console.WriteLine("║  Требуется разместить n модулей на прямоугольном      ║");
        Console.WriteLine("║  поле размером h×w метров. Каждый модуль имеет        ║");
        Console.WriteLine("║  размер a×b метров и может быть окружен защитным      ║");
        Console.WriteLine("║  слоем толщиной d метров с каждой стороны.            ║");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  УСЛОВИЯ:                                              ║");
        Console.WriteLine("║  • Модули размещаются в виде регулярной сетки          ║");
        Console.WriteLine("║  • Все модули имеют одинаковую толщину защиты          ║");
        Console.WriteLine("║  • Модуль с защитой имеет размер (a+2d)×(b+2d)         ║");
        Console.WriteLine("║  • Модули могут быть повернуты на 90°                  ║");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  ЦЕЛЬ:                                                 ║");
        Console.WriteLine("║  Найти максимальную толщину защитного слоя d,          ║");
        Console.WriteLine("║  при которой все модули помещаются на поле.            ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
    }
}