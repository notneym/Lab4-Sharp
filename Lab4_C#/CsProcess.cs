using System;
using System.Diagnostics;
using System.Threading.Tasks;

internal class CsProcess
{
    public string Name { get; }
    public int LifeSeconds { get; }
    public Process Process { get; private set; }

    public CsProcess(string name, int lifeSeconds = 60)
    {
        Name = name;
        LifeSeconds = lifeSeconds;
    }

    public void Start(bool ownConsole = true, bool writeToParentConsole = false)
    {
        if (IsActive())
            return;

        var info = new ProcessStartInfo();

        if (writeToParentConsole)
        {
            info.FileName = "cmd.exe";
            info.Arguments = $"/c echo [{Name}] started & ping 127.0.0.1 -n {LifeSeconds} > nul & echo [{Name}] finished";
            info.UseShellExecute = false;
            info.CreateNoWindow = true;
        }
        else
        {
            info.FileName = @"C:\Windows\System32\ping.exe";
            info.Arguments = $"127.0.0.1 -n {LifeSeconds}";
            info.UseShellExecute = false;
            info.CreateNoWindow = !ownConsole;
        }

        Process = Process.Start(info);
        Console.WriteLine($"{Name} запущено, PID = {Process.Id}");
    }

    public bool IsActive()
    {
        return Process != null && !Process.HasExited;
    }

    public void Kill()
    {
        if (IsActive())
        {
            Process.Kill(true);
            Process.WaitForExit();
            Console.WriteLine($"{Name} примусово завершено");
        }
        else
        {
            Console.WriteLine($"{Name} уже завершений");
        }
    }

    public async Task<bool> WaitAsync(int milliseconds)
    {
        int elapsed = 0;

        while (elapsed < milliseconds)
        {
            if (!IsActive())
                return true;

            await Task.Delay(100);
            elapsed += 100;
        }

        return !IsActive();
    }
}