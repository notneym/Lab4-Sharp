using System.Collections.Generic;

internal static class ProcessFactory
{
    public static List<OsProcess> CreateOsProcesses(int count, int lifeSeconds = 60)
    {
        var list = new List<OsProcess>();

        for (int i = 1; i <= count; i++)
            list.Add(new OsProcess($"OS_Process_{i}", lifeSeconds));

        return list;
    }

    public static List<CsProcess> CreateCsProcesses(int count, int lifeSeconds = 60)
    {
        var list = new List<CsProcess>();

        for (int i = 1; i <= count; i++)
        {
            var p = new CsProcess($"CS_Process_{i}", lifeSeconds);
            p.Start();
            list.Add(p);
        }

        return list;
    }
}
