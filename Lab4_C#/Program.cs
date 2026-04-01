using System;
using System.Threading.Tasks;

internal class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("======================================");
            Console.WriteLine("Оберіть завдання:");
            Console.WriteLine("1  - OS");
            Console.WriteLine("2  - C#");
            Console.WriteLine("3  - OS");
            Console.WriteLine("4  - C#");
            Console.WriteLine("5  - C#");
            Console.WriteLine("6  - C#");
            Console.WriteLine("7  - C#");
            Console.WriteLine("8  - C#");
            Console.WriteLine("9  - OS");
            Console.WriteLine("10 - C#");
            Console.WriteLine("11 - OS");
            Console.WriteLine("12 - OS");
            Console.WriteLine("13 - C#");
            Console.WriteLine("14 - C#");
            Console.WriteLine("15 - C#");
            Console.WriteLine("16 - OS");
            Console.WriteLine("0  - Вихід");
            Console.WriteLine("======================================");

            string input = Console.ReadLine();
            Console.Clear();

            switch (input)
            {
                case "1":
                    OsTasks.Task1();
                    break;
                case "2":
                    await CsTasks.Task2();
                    break;
                case "3":
                    OsTasks.Task3();
                    break;
                case "4":
                    await CsTasks.Task4();
                    break;
                case "5":
                    await CsTasks.Task5();
                    break;
                case "6":
                    await CsTasks.Task6();
                    break;
                case "7":
                    await CsTasks.Task7();
                    break;
                case "8":
                    await KeyboardTasks.Task8();
                    break;
                case "9":
                    OsTasks.Task9();
                    break;
                case "10":
                    await CsTasks.Task10();
                    break;
                case "11":
                    OsTasks.Task11();
                    break;
                case "12":
                    OsTasks.Task12();
                    break;
                case "13":
                    await CsTasks.Task13();
                    break;
                case "14":
                    await KeyboardTasks.Task14();
                    break;
                case "15":
                    await CsTasks.Task15();
                    break;
                case "16":
                    OsTasks.Task16();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невірний вибір");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}