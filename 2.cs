using System;

class Program
{
    // Метод для проверки, что число шестизначное
    static bool IsSixDigit(int number)
    {
        return number >= 100000 && number <= 999999;
    }

    // Метод для получения конкретной цифры числа (справа налево, начиная с 0)
    static int GetDigit(int number, int position)
    {
        // Убираем ненужные правые цифры
        int temp = number;
        for (int i = 0; i < position; i++)
        {
            temp /= 10;
        }
        // Получаем последнюю цифру
        return temp % 10;
    }

    // Метод для вычисления суммы первых трёх цифр
    static int GetFirstThreeSum(int number)
    {
        int digit1 = GetDigit(number, 5); 
        int digit2 = GetDigit(number, 4); 
        int digit3 = GetDigit(number, 3); 
        return digit1 + digit2 + digit3;
    }

    // Метод для вычисления суммы последних трёх цифр
    static int GetLastThreeSum(int number)
    {
        int digit4 = GetDigit(number, 2); 
        int digit5 = GetDigit(number, 1);
        int digit6 = GetDigit(number, 0);
        return digit4 + digit5 + digit6;
    }

    // Метод для проверки, является ли билет счастливым
    static bool IsLuckyTicket(int ticketNumber)
    {
        if (!IsSixDigit(ticketNumber))
        {
            return false;
        }

        int sumFirst = GetFirstThreeSum(ticketNumber);
        int sumLast = GetLastThreeSum(ticketNumber);

        return sumFirst == sumLast;
    }

    // Метод для красивого вывода цифр билета
    static void PrintTicketInfo(int ticketNumber)
    {

        Console.WriteLine("       АНАЛИЗ БИЛЕТА № {0:D6}        ", ticketNumber);


        int d1 = GetDigit(ticketNumber, 5);
        int d2 = GetDigit(ticketNumber, 4);
        int d3 = GetDigit(ticketNumber, 3);
        int d4 = GetDigit(ticketNumber, 2);
        int d5 = GetDigit(ticketNumber, 1);
        int d6 = GetDigit(ticketNumber, 0);

        Console.WriteLine("║                                        ║");
        Console.WriteLine("║       {0}  {1}  {2}    {3}  {4}  {5}        ║", d1, d2, d3, d4, d5, d6);
        Console.WriteLine("║       └──┴──┘    └──┴──┘        ║");

        int sumFirst = d1 + d2 + d3;
        int sumLast = d4 + d5 + d6;

        Console.WriteLine("║         ↓           ↓            ║");
        Console.WriteLine("║        {0,2}          {1,2}            ║", sumFirst, sumLast);
        Console.WriteLine("║                                        ║");

        if (sumFirst == sumLast)
        {
            Console.WriteLine("║        СЧАСТЛИВЫЙ БИЛЕТ!          ║");
        }
        else
        {
            Console.WriteLine("║        Обычный билет               ║");
        }

        Console.WriteLine("╚════════════════════════════════════════╝\n");
    }

    // Метод для подсчета количества счастливых билетов в диапазоне
    static int CountLuckyTickets(int from, int to)
    {
        int count = 0;
        for (int i = from; i <= to; i++)
        {
            if (IsSixDigit(i) && IsLuckyTicket(i))
            {
                count++;
            }
        }
        return count;
    }

    static void Main()
    {

        Console.WriteLine("    ПРОВЕРКА СЧАСТЛИВЫХ БИЛЕТОВ       ");


        bool continueProgram = true;

        while (continueProgram)
        {
            Console.WriteLine("Выберите режим работы:");
            Console.WriteLine("1 - Проверить один билет");
            Console.WriteLine("2 - Найти счастливые билеты в диапазоне");
            Console.WriteLine("3 - Проверить примеры из задания");
            Console.WriteLine("0 - Выход");
            Console.Write("\nВаш выбор: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("\n Ошибка: введите число от 0 до 3\n");
                continue;
            }

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    CheckSingleTicket();
                    break;

                case 2:
                    FindLuckyTicketsInRange();
                    break;

                case 3:
                    CheckExamples();
                    break;

                case 0:
                    continueProgram = false;
                    Console.WriteLine("Программа завершена. До свидания!");
                    break;

                default:
                    Console.WriteLine(" Ошибка: выберите пункт от 0 до 3\n");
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

    static void CheckSingleTicket()
    {
        Console.Write("Введите шестизначный номер билета: ");
        
        if (!int.TryParse(Console.ReadLine(), out int ticketNumber))
        {
            Console.WriteLine("\n Ошибка: введите корректное целое число");
            return;
        }

        if (!IsSixDigit(ticketNumber))
        {
            Console.WriteLine("\n Ошибка: номер билета должен быть шестизначным (от 100000 до 999999)");
            return;
        }

        PrintTicketInfo(ticketNumber);
    }

    static void FindLuckyTicketsInRange()
    {
        Console.Write("Введите начало диапазона (от 100000): ");
        if (!int.TryParse(Console.ReadLine(), out int from) || from < 100000)
        {
            Console.WriteLine("\n Ошибка: введите число >= 100000");
            return;
        }

        Console.Write("Введите конец диапазона (до 999999): ");
        if (!int.TryParse(Console.ReadLine(), out int to) || to > 999999 || to < from)
        {
            Console.WriteLine("\n Ошибка: введите корректный конец диапазона");
            return;
        }

        Console.WriteLine("\n Идет поиск счастливых билетов...\n");

        int count = 0;
        int displayed = 0;
        int maxDisplay = 20;

        for (int i = from; i <= to; i++)
        {
            if (IsLuckyTicket(i))
            {
                count++;
                if (displayed < maxDisplay)
                {
                    int d1 = GetDigit(i, 5);
                    int d2 = GetDigit(i, 4);
                    int d3 = GetDigit(i, 3);
                    int d4 = GetDigit(i, 2);
                    int d5 = GetDigit(i, 1);
                    int d6 = GetDigit(i, 0);
                    int sum = d1 + d2 + d3;
                    
                    Console.WriteLine("✓ {0:D6} ({1}{2}{3} = {4} = {5}{6}{7})", 
                        i, d1, d2, d3, sum, d4, d5, d6);
                    displayed++;
                }
            }
        }

        if (count > maxDisplay)
        {
            Console.WriteLine("... и еще {0} билетов", count - maxDisplay);
        }


        Console.WriteLine("Найдено счастливых билетов: {0}", count);
        
        int totalTickets = to - from + 1;
        double percentage = (double)count / totalTickets * 100;
        Console.WriteLine("Процент счастливых билетов: {0:F2}%", percentage);

    }

    static void CheckExamples()
    {
        Console.WriteLine("Проверка примеров из задания:\n");

        int example1 = 777777;
        int example2 = 255642;
        int example3 = 123456;

        PrintTicketInfo(example1);
        PrintTicketInfo(example2);
        PrintTicketInfo(example3);

        Console.WriteLine("Дополнительные примеры:\n");
        PrintTicketInfo(100001);
        PrintTicketInfo(123321);
        PrintTicketInfo(999999);
    }
}