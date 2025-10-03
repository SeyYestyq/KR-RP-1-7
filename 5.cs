using System;

class CoffeeMachine
{
    // Константы для напитков
    private const int AMERICANO_WATER = 300;  // мл воды для американо
    private const int AMERICANO_MILK = 0;     // мл молока для американо
    private const int AMERICANO_PRICE = 150;  // цена американо в рублях

    private const int LATTE_WATER = 30;       // мл воды для латте
    private const int LATTE_MILK = 270;       // мл молока для латте
    private const int LATTE_PRICE = 170;      // цена латте в рублях

    // Текущие запасы
    private int water;                        // текущий запас воды
    private int milk;                         // текущий запас молока

    // Статистика продаж
    private int americanoCount = 0;           // количество проданных американо
    private int latteCount = 0;               // количество проданных латте
    private int totalRevenue = 0;             // общий заработок
    private int servedCustomers = 0;          // обслужено клиентов
    private int rejectedOrders = 0;           // отклонено заказов

    // Начальные значения для отчета
    private int initialWater;
    private int initialMilk;

    // Запуск кофейного аппарата
    public void Start()
    {
        ShowWelcomeScreen();
        InitializeResources();
        RunServiceLoop();
        ShowFinalReport();
    }

    // Приветственный экран
    private void ShowWelcomeScreen()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              КОФЕЙНЫЙ АППАРАТ v2.0                     ║");
        Console.WriteLine("║                 Добро пожаловать!                      ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
    }

    // Инициализация ресурсов
    private void InitializeResources()
    {
        Console.WriteLine("═══════════════ ИНИЦИАЛИЗАЦИЯ АППАРАТА ═══════════════\n");
        
        while (true)
        {
            Console.Write("Введите количество воды (мл): ");
            if (int.TryParse(Console.ReadLine(), out int w) && w >= 0)
            {
                water = w;
                initialWater = w;
                break;
            }
            Console.WriteLine(" Ошибка: введите неотрицательное число\n");
        }

        while (true)
        {
            Console.Write("Введите количество молока (мл): ");
            if (int.TryParse(Console.ReadLine(), out int m) && m >= 0)
            {
                milk = m;
                initialMilk = m;
                break;
            }
            Console.WriteLine(" Ошибка: введите неотрицательное число\n");
        }

        Console.WriteLine("\n Аппарат готов к работе!");
        Console.WriteLine($" Залито воды: {water} мл");
        Console.WriteLine($" Залито молока: {milk} мл\n");
        
        ShowMenu();
    }

    // Отображение меню напитков
    private void ShowMenu()
    {
        Console.WriteLine("┌────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                      МЕНЮ НАПИТКОВ                     │");
        Console.WriteLine("├────────────────────────────────────────────────────────────┤");
        Console.WriteLine("│  1. АМЕРИКАНО                             150 руб.    │");
        Console.WriteLine("│     Вода: 300 мл                                       │");
        Console.WriteLine("│                                                            │");
        Console.WriteLine("│  2. ЛАТТЕ                                 170 руб.    │");
        Console.WriteLine("│     Вода: 30 мл | Молоко: 270 мл                       │");
        Console.WriteLine("└────────────────────────────────────────────────────────────┘\n");
    }

    // Основной цикл обслуживания
    private void RunServiceLoop()
    {
        Console.WriteLine("══════════════════ НАЧАЛО СМЕНЫ ══════════════════\n");
        
        while (CanMakeAnyDrink())
        {
            servedCustomers++;
            Console.WriteLine($"━━━━━━━━━━━━━━ КЛИЕНТ #{servedCustomers} ━━━━━━━━━━━━━━");
            Console.WriteLine($"Остатки: Вода {water} мл | Молоко {milk} мл");
            Console.WriteLine();

            ProcessOrder();
            
            Console.WriteLine();
        }

        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║      ИНГРЕДИЕНТЫ ПОДОШЛИ К КОНЦУ!                     ║");
        Console.WriteLine("║       Аппарат завершает работу                         ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
    }

    // Проверка возможности приготовления хотя бы одного напитка
    private bool CanMakeAnyDrink()
    {
        bool canMakeAmericano = water >= AMERICANO_WATER;
        bool canMakeLatte = water >= LATTE_WATER && milk >= LATTE_MILK;
        
        return canMakeAmericano || canMakeLatte;
    }

    // Обработка заказа
    private void ProcessOrder()
    {
        Console.Write("Выберите напиток (1 - Американо, 2 - Латте): ");
        string input = Console.ReadLine();

        if (input != "1" && input != "2")
        {
            Console.WriteLine(" Неверный выбор! Пожалуйста, выберите 1 или 2.");
            rejectedOrders++;
            return;
        }

        int choice = int.Parse(input);

        switch (choice)
        {
            case 1:
                MakeAmericano();
                break;
            case 2:
                MakeLatte();
                break;
        }
    }

    // Приготовление американо
    private void MakeAmericano()
    {
        Console.WriteLine("\n┌────────────────────────────────────────┐");
        Console.WriteLine("│      Заказ: АМЕРИКАНО                  │");
        Console.WriteLine("└────────────────────────────────────────┘");

        if (water >= AMERICANO_WATER)
        {
            // Анимация приготовления
            Console.Write("Приготовление");
            for (int i = 0; i < 3; i++)
            {
                System.Threading.Thread.Sleep(300);
                Console.Write(".");
            }
            Console.WriteLine();

            water -= AMERICANO_WATER;
            americanoCount++;
            totalRevenue += AMERICANO_PRICE;

            Console.WriteLine("\n ВАШ НАПИТОК ГОТОВ!");
            Console.WriteLine($"├─ Напиток: Американо");
            Console.WriteLine($"├─ Стоимость: {AMERICANO_PRICE} руб.");
            Console.WriteLine($"├─ Использовано воды: {AMERICANO_WATER} мл");
            Console.WriteLine($"└─ Остаток воды: {water} мл");
        }
        else
        {
            Console.WriteLine("\n НЕ ХВАТАЕТ ВОДЫ");
            Console.WriteLine($"├─ Требуется: {AMERICANO_WATER} мл");
            Console.WriteLine($"├─ Доступно: {water} мл");
            Console.WriteLine($"└─ Не хватает: {AMERICANO_WATER - water} мл");
            rejectedOrders++;
        }
    }

    // Приготовление латте
    private void MakeLatte()
    {
        Console.WriteLine("\n┌────────────────────────────────────────┐");
        Console.WriteLine("│        Заказ: ЛАТТЕ                    │");
        Console.WriteLine("└────────────────────────────────────────┘");

        bool enoughWater = water >= LATTE_WATER;
        bool enoughMilk = milk >= LATTE_MILK;

        if (enoughWater && enoughMilk)
        {
            // Анимация приготовления
            Console.Write("Приготовление");
            for (int i = 0; i < 3; i++)
            {
                System.Threading.Thread.Sleep(300);
                Console.Write(".");
            }
            Console.WriteLine();

            water -= LATTE_WATER;
            milk -= LATTE_MILK;
            latteCount++;
            totalRevenue += LATTE_PRICE;

            Console.WriteLine("\n ВАШ НАПИТОК ГОТОВ!");
            Console.WriteLine($"├─ Напиток: Латте");
            Console.WriteLine($"├─ Стоимость: {LATTE_PRICE} руб.");
            Console.WriteLine($"├─ Использовано воды: {LATTE_WATER} мл");
            Console.WriteLine($"├─ Использовано молока: {LATTE_MILK} мл");
            Console.WriteLine($"├─ Остаток воды: {water} мл");
            Console.WriteLine($"└─ Остаток молока: {milk} мл");
        }
        else
        {
            if (!enoughWater && !enoughMilk)
            {
                Console.WriteLine("\n НЕ ХВАТАЕТ ВОДЫ И МОЛОКА");
                Console.WriteLine("Вода:");
                Console.WriteLine($"├─ Требуется: {LATTE_WATER} мл");
                Console.WriteLine($"├─ Доступно: {water} мл");
                Console.WriteLine($"└─ Не хватает: {LATTE_WATER - water} мл");
                Console.WriteLine("Молоко:");
                Console.WriteLine($"├─ Требуется: {LATTE_MILK} мл");
                Console.WriteLine($"├─ Доступно: {milk} мл");
                Console.WriteLine($"└─ Не хватает: {LATTE_MILK - milk} мл");
            }
            else if (!enoughWater)
            {
                Console.WriteLine("\n НЕ ХВАТАЕТ ВОДЫ");
                Console.WriteLine($"├─ Требуется: {LATTE_WATER} мл");
                Console.WriteLine($"├─ Доступно: {water} мл");
                Console.WriteLine($"└─ Не хватает: {LATTE_WATER - water} мл");
            }
            else // !enoughMilk
            {
                Console.WriteLine("\n НЕ ХВАТАЕТ МОЛОКА");
                Console.WriteLine($"├─ Требуется: {LATTE_MILK} мл");
                Console.WriteLine($"├─ Доступно: {milk} мл");
                Console.WriteLine($"└─ Не хватает: {LATTE_MILK - milk} мл");
            }
            rejectedOrders++;
        }
    }

    // Итоговый отчет
    private void ShowFinalReport()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              ОТЧЕТ ЗА СМЕНУ                            ║");
        Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  СОСТОЯНИЕ ИНГРЕДИЕНТОВ:                               ║");
        Console.WriteLine($"║  Остаток воды:           {water,10} мл                    ║");
        Console.WriteLine($"║  Остаток молока:         {milk,10} мл                    ║");
        Console.WriteLine("║                                                            ║");
        
        int usedWater = initialWater - water;
        int usedMilk = initialMilk - milk;
        
        Console.WriteLine("║  ИСПОЛЬЗОВАНО ИНГРЕДИЕНТОВ:                            ║");
        Console.WriteLine($"║  Использовано воды:      {usedWater,10} мл / {initialWater} мл      ║");
        Console.WriteLine($"║  Использовано молока:    {usedMilk,10} мл / {initialMilk} мл      ║");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  СТАТИСТИКА ПРОДАЖ:                                    ║");
        Console.WriteLine($"║  Приготовлено Американо: {americanoCount,10} шт.                ║");
        Console.WriteLine($"║  Приготовлено Латте:     {latteCount,10} шт.                ║");
        Console.WriteLine($"║  ═══════════════════════════════════════                ║");
        Console.WriteLine($"║  ВСЕГО НАПИТКОВ:         {americanoCount + latteCount,10} шт.                ║");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  ФИНАНСОВЫЕ ПОКАЗАТЕЛИ:                                ║");
        
        int americanoRevenue = americanoCount * AMERICANO_PRICE;
        int latteRevenue = latteCount * LATTE_PRICE;
        
        Console.WriteLine($"║  Выручка с Американо:    {americanoRevenue,10} руб.               ║");
        Console.WriteLine($"║  Выручка с Латте:        {latteRevenue,10} руб.               ║");
        Console.WriteLine($"║  ═══════════════════════════════════════                ║");
        Console.WriteLine($"║  ИТОГОВЫЙ ЗАРАБОТОК:     {totalRevenue,10} руб.               ║");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  ОБСЛУЖИВАНИЕ КЛИЕНТОВ:                                ║");
        Console.WriteLine($"║  Обслужено клиентов:     {servedCustomers,10}                      ║");
        Console.WriteLine($"║  Успешных заказов:       {americanoCount + latteCount,10}                      ║");
        Console.WriteLine($"║  Отклонено заказов:      {rejectedOrders,10}                      ║");
        
        if (servedCustomers > 0)
        {
            double successRate = ((double)(americanoCount + latteCount) / servedCustomers) * 100;
            Console.WriteLine($"║  Процент успеха:         {successRate,9:F1}%                    ║");
        }
        
        Console.WriteLine("║                                                            ║");
        
        // Анализ эффективности
        if (americanoCount + latteCount > 0)
        {
            double avgRevenue = (double)totalRevenue / (americanoCount + latteCount);
            Console.WriteLine("║  АНАЛИЗ:                                               ║");
            Console.WriteLine($"║  Средний чек:            {avgRevenue,9:F2} руб.               ║");
            
            string popularDrink = americanoCount > latteCount ? "Американо" : 
                                 latteCount > americanoCount ? "Латте" : "Равно";
            Console.WriteLine($"║  Популярный напиток:     {popularDrink,-10}                  ║");
        }
        
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║        Спасибо за работу! Смена завершена.            ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
    }

    static void Main()
    {
        CoffeeMachine machine = new CoffeeMachine();
        machine.Start();
        
        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}