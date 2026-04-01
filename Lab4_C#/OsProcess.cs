using System;
using System.Runtime.InteropServices;

internal class OsProcess : IDisposable
{
    public string Name { get; }
    public IntPtr Handle { get; private set; }
    public IntPtr ThreadHandle { get; private set; }
    public uint Id { get; private set; }

    public OsProcess(string name, int lifeSeconds = 60)
    {
        Name = name;

        var si = new NativeMethods.STARTUPINFO();
        si.cb = (uint)Marshal.SizeOf<NativeMethods.STARTUPINFO>();
        si.lpTitle = name;

        string app = @"C:\Windows\System32\ping.exe";
        string cmdLine = $"ping.exe 127.0.0.1 -n {lifeSeconds}";

        bool result = NativeMethods.CreateProcess(
            app,
            cmdLine,
            IntPtr.Zero,
            IntPtr.Zero,
            false,
            NativeMethods.CREATE_NEW_CONSOLE,
            IntPtr.Zero,
            null,
            ref si,
            out var pi
        );

        if (!result)
            throw new Exception($"Не вдалося створити процес {name}");

        Handle = pi.hProcess;
        ThreadHandle = pi.hThread;
        Id = pi.dwProcessId;

        Console.WriteLine($"{Name} запущено, PID = {Id}");
    }

    public bool IsActive()
    {
        if (Handle == IntPtr.Zero)
            return false;

        bool ok = NativeMethods.GetExitCodeProcess(Handle, out uint code);
        if (!ok)
            return false;

        return code == NativeMethods.STILL_ACTIVE;
    }

    public bool Wait(uint ms)
    {
        return NativeMethods.WaitForSingleObject(Handle, ms) == NativeMethods.WAIT_OBJECT_0;
    }

    public void Kill()
    {
        if (IsActive())
        {
            bool result = NativeMethods.TerminateProcess(Handle, 1);
            Console.WriteLine(result
                ? $"{Name} примусово завершено"
                : $"{Name} не вдалося завершити");
        }
        else
        {
            Console.WriteLine($"{Name} уже завершений");
        }
    }

    public void Dispose()
    {
        if (ThreadHandle != IntPtr.Zero)
        {
            NativeMethods.CloseHandle(ThreadHandle);
            ThreadHandle = IntPtr.Zero;
        }

        if (Handle != IntPtr.Zero)
        {
            NativeMethods.CloseHandle(Handle);
            Handle = IntPtr.Zero;
        }
    }
}