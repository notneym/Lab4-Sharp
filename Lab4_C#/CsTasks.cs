using System;
using System.Threading.Tasks;

internal static class CsTasks
{
    public static async Task Task2()
    {
        Console.WriteLine("Завдання 2");

        var p1 = new CsProcess("P1", 5);
        var p2 = new CsProcess("P2", 60);

        p1.Start(true);
        p2.Start(true);

        Console.WriteLine("Запущено 2 процеси");
        Console.WriteLine("Очікування до 10 секунд...");

        int elapsed = 0;
        bool oneFinished = false;
        int finishedIndex = -1;

        while (elapsed < 10000)
        {
            if (!p1.IsActive())
            {
                oneFinished = true;
                finishedIndex = 1;
                Console.WriteLine("Перший процес завершився");
                break;
            }

            if (!p2.IsActive())
            {
                oneFinished = true;
                finishedIndex = 2;
                Console.WriteLine("Другий процес завершився");
                break;
            }

            await Task.Delay(100);
            elapsed += 100;
        }

        if (oneFinished)
        {
            Console.WriteLine("Один з процесів завершився протягом 10 секунд");
            Console.WriteLine("Через 5 секунд завершуємо інший процес...");
            await Task.Delay(5000);

            if (finishedIndex == 1 && p2.IsActive())
                p2.Kill();

            if (finishedIndex == 2 && p1.IsActive())
                p1.Kill();
        }
        else
        {
            Console.WriteLine("За 10 секунд жоден процес не завершився");
            if (p1.IsActive()) p1.Kill();

            Console.WriteLine("Через 3 секунди завершуємо другий процес...");
            await Task.Delay(3000);

            if (p2.IsActive())
                p2.Kill();
        }

        Console.WriteLine("Завдання 2 завершено");
    }

    public static async Task Task4()
    {
        Console.WriteLine("Завдання 4");

        var p1 = new CsProcess("P1", 60);
        var p2 = new CsProcess("P2", 5);
        var p3 = new CsProcess("P3", 60);

        p1.Start(true);
        p2.Start(true);
        p3.Start(true);

        Console.WriteLine("Запущено 3 процеси");
        Console.WriteLine("Очікування до 7 секунд...");

        int elapsed = 0;
        bool secondFinishedFirst = false;

        while (elapsed < 7000)
        {
            if (!p2.IsActive())
            {
                secondFinishedFirst = true;
                Console.WriteLine("Другий процес завершився першим");
                break;
            }

            if (!p1.IsActive() || !p3.IsActive())
                break;

            await Task.Delay(100);
            elapsed += 100;
        }

        if (secondFinishedFirst)
        {
            if (p3.IsActive()) p3.Kill();
            Console.WriteLine("Через 4 секунди завершуємо перший процес...");
            await Task.Delay(4000);
            if (p1.IsActive()) p1.Kill();
        }
        else
        {
            Console.WriteLine("Умова не спрацювала");
            Console.WriteLine("Через 5 секунд завершуємо всі працюючі процеси...");
            await Task.Delay(5000);

            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }

        Console.WriteLine("Завдання 4 завершено");
    }

    public static async Task Task5()
    {
        Console.WriteLine("Завдання 5");

        var p1 = new CsProcess("P1", 5);
        var p2 = new CsProcess("P2", 60);

        p1.Start(false, true);
        p2.Start(false, true);

        Console.WriteLine("Запущено 2 процеси");
        Console.WriteLine("Вивід іде у батьківське вікно");
        Console.WriteLine("Очікування до 12 секунд...");

        int elapsed = 0;
        bool oneFinished = false;
        int finishedIndex = -1;

        while (elapsed < 12000)
        {
            if (!p1.IsActive())
            {
                oneFinished = true;
                finishedIndex = 1;
                Console.WriteLine("Перший процес завершився");
                break;
            }

            if (!p2.IsActive())
            {
                oneFinished = true;
                finishedIndex = 2;
                Console.WriteLine("Другий процес завершився");
                break;
            }

            await Task.Delay(100);
            elapsed += 100;
        }

        if (oneFinished)
        {
            Console.WriteLine("Через 4 секунди завершимо інший процес...");
            await Task.Delay(4000);

            if (finishedIndex == 1 && p2.IsActive()) p2.Kill();
            if (finishedIndex == 2 && p1.IsActive()) p1.Kill();
        }
        else
        {
            Console.WriteLine("За 12 секунд ніхто не завершився, завершуємо всі процеси");
            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
        }

        Console.WriteLine("Завдання 5 завершено");
    }

    public static async Task Task6()
    {
        Console.WriteLine("Завдання 6");

        var p1 = new CsProcess("P1", 60);
        var p2 = new CsProcess("P2", 60);
        var p3 = new CsProcess("P3", 5);

        p1.Start(true);
        p2.Start(true);
        p3.Start(true);

        Console.WriteLine("Запущено 3 процеси");
        Console.WriteLine("Очікування до 8 секунд...");

        int elapsed = 0;
        bool thirdFinishedFirst = false;

        while (elapsed < 8000)
        {
            if (!p3.IsActive())
            {
                thirdFinishedFirst = true;
                Console.WriteLine("Третій процес завершився першим");
                break;
            }

            if (!p1.IsActive() || !p2.IsActive())
                break;

            await Task.Delay(100);
            elapsed += 100;
        }

        if (thirdFinishedFirst)
        {
            if (p2.IsActive()) p2.Kill();
            Console.WriteLine("Другий процес завершено");
            Console.WriteLine("Очікуємо завершення першого процесу...");

            while (p1.IsActive())
                await Task.Delay(200);
        }
        else
        {
            Console.WriteLine("Умова не спрацювала");
            Console.WriteLine("Очікуємо завершення активних процесів...");

            while (p1.IsActive() || p2.IsActive() || p3.IsActive())
                await Task.Delay(200);
        }

        Console.WriteLine("Завдання 6 завершено");
    }

    public static async Task Task7()
    {
        Console.WriteLine("Завдання 7");

        var p = new CsProcess("P1", 5);
        p.Start(true);

        Console.WriteLine("Запущено 1 процес");
        Console.WriteLine("Очікуємо до 10 секунд...");

        bool finishedIn10 = await p.WaitAsync(10000);

        if (finishedIn10)
        {
            Console.WriteLine("Процес завершився протягом 10 секунд");
            Console.WriteLine("Через 5 секунд запускаємо його знову...");
            await Task.Delay(5000);

            p = new CsProcess("P1_Restarted", 60);
            p.Start(true);

            Console.WriteLine("Через 3 секунди завершуємо його...");
            await Task.Delay(3000);

            if (p.IsActive()) p.Kill();
        }
        else
        {
            Console.WriteLine("Процес не завершився за 10 секунд");
            Console.WriteLine("Ще через 5 секунд завершуємо його...");
            await Task.Delay(5000);

            if (p.IsActive()) p.Kill();
        }

        Console.WriteLine("Завдання 7 завершено");
    }

    public static async Task Task10()
    {
        Console.WriteLine("Завдання 10");

        var p1 = new CsProcess("P1", 60);
        var p2 = new CsProcess("P2", 5);
        var p3 = new CsProcess("P3", 60);

        p1.Start(true);
        p2.Start(true);
        p3.Start(true);

        Console.WriteLine("Запущено 3 процеси");
        Console.WriteLine("Очікуємо, який завершиться першим...");

        int firstFinished = -1;

        while (true)
        {
            if (!p1.IsActive())
            {
                firstFinished = 1;
                Console.WriteLine("Першим завершився перший процес");
                break;
            }

            if (!p2.IsActive())
            {
                firstFinished = 2;
                Console.WriteLine("Першим завершився другий процес");
                break;
            }

            if (!p3.IsActive())
            {
                firstFinished = 3;
                Console.WriteLine("Першим завершився третій процес");
                break;
            }

            await Task.Delay(100);
        }

        if (firstFinished == 2)
        {
            Console.WriteLine("Через 3 секунди завершуємо інші активні процеси...");
            await Task.Delay(3000);
            if (p1.IsActive()) p1.Kill();
            if (p3.IsActive()) p3.Kill();
        }
        else
        {
            Console.WriteLine("Через 5 секунд завершуємо всі активні процеси...");
            await Task.Delay(5000);
            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }

        Console.WriteLine("Завдання 10 завершено");
    }

    public static async Task Task13()
    {
        Console.WriteLine("Завдання 13");

        var p1 = new CsProcess("P1", 5);
        p1.Start(true);
        Console.WriteLine("Перший процес запущено");

        await Task.Delay(5000);
        var p2 = new CsProcess("P2", 60);
        p2.Start(true);
        Console.WriteLine("Другий процес запущено через 5 секунд");

        await Task.Delay(5000);
        var p3 = new CsProcess("P3", 60);
        p3.Start(true);
        Console.WriteLine("Третій процес запущено ще через 5 секунд");

        Console.WriteLine("Через 6 секунд перевіряємо, чи завершився перший процес...");
        await Task.Delay(6000);

        if (!p1.IsActive())
        {
            Console.WriteLine("Перший процес завершився");
            if (p2.IsActive()) p2.Kill();
            Console.WriteLine("Через 5 секунд завершуємо останній процес...");
            await Task.Delay(5000);
            if (p3.IsActive()) p3.Kill();
        }
        else
        {
            Console.WriteLine("Умова не спрацювала, завершуємо всі активні процеси");
            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }

        Console.WriteLine("Завдання 13 завершено");
    }

    public static async Task Task15()
    {
        Console.WriteLine("Завдання 15");

        var p1 = new CsProcess("P1", 60);
        var p2 = new CsProcess("P2", 5);
        var p3 = new CsProcess("P3", 60);

        p1.Start(true);
        p2.Start(true);
        p3.Start(true);

        Console.WriteLine("Запущено 3 процеси");
        Console.WriteLine("Очікуємо до 10 секунд, чи завершиться другий процес...");

        bool secondFinished = false;
        int elapsed = 0;

        while (elapsed < 10000)
        {
            if (!p2.IsActive())
            {
                secondFinished = true;
                Console.WriteLine("Другий процес завершився");
                break;
            }

            await Task.Delay(100);
            elapsed += 100;
        }

        if (secondFinished)
        {
            Console.WriteLine("Перезапускаємо другий процес");
            var restarted = new CsProcess("P2_Restarted", 60);
            restarted.Start(true);

            Console.WriteLine("Через 5 секунд завершуємо всі активні процеси...");
            await Task.Delay(5000);

            if (p1.IsActive()) p1.Kill();
            if (restarted.IsActive()) restarted.Kill();
            if (p3.IsActive()) p3.Kill();
        }
        else
        {
            Console.WriteLine("Другий процес не завершився за 10 секунд");
            Console.WriteLine("Завершуємо активні процеси");
            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }

        Console.WriteLine("Завдання 15 завершено");
    }
}