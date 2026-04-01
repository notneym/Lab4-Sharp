using System;
using System.Threading.Tasks;

internal static class KeyboardTasks
{
    public static async Task Task8()
    {
        Console.WriteLine("Завдання 8");

        var p1 = new CsProcess("P1", 60);
        var p2 = new CsProcess("P2", 60);

        p1.Start(true);
        p2.Start(true);

        bool run = true;

        while (run)
        {
            Console.Clear();
            Console.WriteLine("Завдання 8");
            Console.WriteLine($"1: {(p1.IsActive() ? "Active" : "Stopped")}");
            Console.WriteLine($"2: {(p2.IsActive() ? "Active" : "Stopped")}");
            Console.WriteLine("Натисни 1 або 2 — якщо відповідний процес завершено, він перезапуститься");
            Console.WriteLine("ESC — вихід і закриття всіх процесів");

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.D1 && !p1.IsActive())
                {
                    Console.WriteLine("Перезапуск першого процесу");
                    p1.Start(true);
                }

                if (key == ConsoleKey.D2 && !p2.IsActive())
                {
                    Console.WriteLine("Перезапуск другого процесу");
                    p2.Start(true);
                }

                if (key == ConsoleKey.Escape)
                    run = false;
            }

            await Task.Delay(200);
        }

        if (p1.IsActive()) p1.Kill();
        if (p2.IsActive()) p2.Kill();

        Console.WriteLine("Завдання 8 завершено");
    }

    public static async Task Task14()
    {
        Console.WriteLine("Завдання 14");

        var p1 = new CsProcess("P1", 60);
        var p2 = new CsProcess("P2", 60);
        var p3 = new CsProcess("P3", 60);

        p1.Start(true);
        p2.Start(true);
        p3.Start(true);

        bool run = true;

        while (run)
        {
            Console.Clear();
            Console.WriteLine("Завдання 14");
            Console.WriteLine($"1: {(p1.IsActive() ? "Active" : "Stopped")}");
            Console.WriteLine($"2: {(p2.IsActive() ? "Active" : "Stopped")}");
            Console.WriteLine($"3: {(p3.IsActive() ? "Active" : "Stopped")}");
            Console.WriteLine("Натисни 1/2/3 — завершити або запустити відповідний процес");
            Console.WriteLine("ESC — вихід і закриття всіх процесів");

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.D1)
                {
                    if (p1.IsActive()) p1.Kill();
                    else p1.Start(true);
                }

                if (key == ConsoleKey.D2)
                {
                    if (p2.IsActive()) p2.Kill();
                    else p2.Start(true);
                }

                if (key == ConsoleKey.D3)
                {
                    if (p3.IsActive()) p3.Kill();
                    else p3.Start(true);
                }

                if (key == ConsoleKey.Escape)
                    run = false;
            }

            await Task.Delay(100);
        }

        if (p1.IsActive()) p1.Kill();
        if (p2.IsActive()) p2.Kill();
        if (p3.IsActive()) p3.Kill();

        Console.WriteLine("Завдання 14 завершено");
    }
}