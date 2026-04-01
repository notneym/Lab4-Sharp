using System;
using System.Collections.Generic;
using System.Threading;

internal static class OsTasks
{
    public static void Task1()
    {
        Console.WriteLine("Завдання 1");
        using var p1 = new OsProcess("P1", 60);
        using var p2 = new OsProcess("P2", 60);
        using var p3 = new OsProcess("P3", 60);

        Console.WriteLine("Створено 3 процеси");
        Console.WriteLine("Очікування 10 секунд...");
        Thread.Sleep(10000);

        bool allActive = p1.IsActive() && p2.IsActive() && p3.IsActive();

        if (allActive)
        {
            Console.WriteLine("Через 10 секунд усі процеси активні");
            p1.Kill();
            Console.WriteLine("Очікування 5 секунд...");
            Thread.Sleep(5000);
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }
        else
        {
            Console.WriteLine("Не всі процеси активні");
            Console.WriteLine("Очікування 3 секунди...");
            Thread.Sleep(3000);
            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }

        Console.WriteLine("Завдання 1 завершено");
    }

    public static void Task3()
    {
        Console.WriteLine("Завдання 3");
        using var p1 = new OsProcess("P1", 5);
        using var p2 = new OsProcess("P2", 60);
        using var p3 = new OsProcess("P3", 60);

        Console.WriteLine("Створено 3 процеси");
        Console.WriteLine("Очікування до 10 секунд, хто завершиться першим...");

        IntPtr[] handles = { p1.Handle, p2.Handle, p3.Handle };
        uint result = NativeMethods.WaitForMultipleObjects((uint)handles.Length, handles, false, 10000);

        if (result == NativeMethods.WAIT_OBJECT_0)
        {
            Console.WriteLine("Першим завершився перший процес");
            if (p2.IsActive()) p2.Kill();
            Console.WriteLine("Очікування 10 секунд...");
            Thread.Sleep(10000);
            if (p3.IsActive()) p3.Kill();
        }
        else
        {
            Console.WriteLine("Першим завершився не перший процес або ніхто не завершився за 10 секунд");
            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }

        Console.WriteLine("Завдання 3 завершено");
    }

    public static void Task9()
    {
        Console.WriteLine("Завдання 9");
        using var p1 = new OsProcess("P1", 60);
        using var p2 = new OsProcess("P2", 60);
        using var p3 = new OsProcess("P3", 60);

        Console.WriteLine("Створено 3 процеси");
        Console.WriteLine("Очікування 5 секунд...");
        Thread.Sleep(5000);

        bool allActive = p1.IsActive() && p2.IsActive() && p3.IsActive();

        if (allActive)
        {
            Console.WriteLine("Усі процеси активні");
            Console.WriteLine("Ще 5 секунд до завершення першого");
            Thread.Sleep(5000);
            if (p1.IsActive()) p1.Kill();

            Console.WriteLine("Ще 5 секунд до завершення другого");
            Thread.Sleep(5000);
            if (p2.IsActive()) p2.Kill();

            Console.WriteLine("Ще 5 секунд до завершення третього");
            Thread.Sleep(5000);
            if (p3.IsActive()) p3.Kill();
        }
        else
        {
            Console.WriteLine("Не всі процеси активні, завершуємо всі активні");
            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }

        Console.WriteLine("Завдання 9 завершено");
    }

    public static void Task11()
    {
        Console.WriteLine("Завдання 11");
        using var p1 = new OsProcess("P1", 60);
        using var p2 = new OsProcess("P2", 60);
        using var p3 = new OsProcess("P3", 60);

        Console.WriteLine("Створено 3 процеси");
        Console.WriteLine("Очікування 5 секунд...");
        Thread.Sleep(5000);

        bool allActive = p1.IsActive() && p2.IsActive() && p3.IsActive();

        if (allActive)
        {
            Console.WriteLine("Усі процеси активні");
            Console.WriteLine("Через 5 секунд завершимо перший процес");
            Thread.Sleep(5000);
            if (p1.IsActive()) p1.Kill();

            while (p1.IsActive())
                Thread.Sleep(100);

            Console.WriteLine("Через 10 секунд після завершення першого завершимо інші");
            Thread.Sleep(10000);
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }
        else
        {
            Console.WriteLine("Не всі процеси активні");
            Console.WriteLine("Через 3 секунди завершимо всі активні");
            Thread.Sleep(3000);
            if (p1.IsActive()) p1.Kill();
            if (p2.IsActive()) p2.Kill();
            if (p3.IsActive()) p3.Kill();
        }

        Console.WriteLine("Завдання 11 завершено");
    }

    public static void Task12()
    {
        Console.WriteLine("Завдання 12");
        using var p1 = new OsProcess("P1", 60);
        using var p2 = new OsProcess("P2", 5);
        using var p3 = new OsProcess("P3", 60);

        Console.WriteLine("Створено 3 процеси");
        Console.WriteLine("Очікування до 10 секунд...");

        IntPtr[] handles = { p1.Handle, p2.Handle, p3.Handle };
        uint result = NativeMethods.WaitForMultipleObjects((uint)handles.Length, handles, false, 10000);

        if (result >= NativeMethods.WAIT_OBJECT_0 && result < NativeMethods.WAIT_OBJECT_0 + 3)
        {
            Console.WriteLine("Один з процесів завершився за 10 секунд");
            var list = new List<OsProcess> { p1, p2, p3 };

            foreach (var p in list)
            {
                if (p.IsActive())
                {
                    p.Kill();
                    Console.WriteLine("Очікування 3 секунди...");
                    Thread.Sleep(3000);
                }
            }
        }
        else
        {
            Console.WriteLine("За 10 секунд ніхто не завершився");
            if (p2.IsActive()) p2.Kill();
            Console.WriteLine("Другий процес завершено, очікуємо завершення інших");

            while (p1.IsActive() || p3.IsActive())
                Thread.Sleep(200);
        }

        Console.WriteLine("Завдання 12 завершено");
    }

    public static void Task16()
    {
        Console.WriteLine("Завдання 16");
        using var p1 = new OsProcess("P1", 60);
        using var p2 = new OsProcess("P2", 5);

        Console.WriteLine("Створено 2 процеси");
        Console.WriteLine("Очікуємо, який завершиться першим...");

        IntPtr[] handles = { p1.Handle, p2.Handle };
        uint result = NativeMethods.WaitForMultipleObjects((uint)handles.Length, handles, false, 60000);

        if (result == NativeMethods.WAIT_OBJECT_0 + 1)
        {
            Console.WriteLine("Першим завершився другий процес");
            if (p1.IsActive()) p1.Kill();
            Console.WriteLine("Запускаємо другий процес знову");
            using var newP2 = new OsProcess("P2_Restarted", 10);
            newP2.Wait(20000);
        }
        else
        {
            Console.WriteLine("Першим завершився не другий процес");
            if (p2.IsActive()) p2.Kill();
            Console.WriteLine("Запускаємо перший процес знову");
            using var newP1 = new OsProcess("P1_Restarted", 10);
            newP1.Wait(20000);
        }

        Console.WriteLine("Завдання 16 завершено");
    }
}