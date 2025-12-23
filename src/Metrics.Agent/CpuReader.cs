public static class CpuReader
{
    private static long lastIdle;
    private static long lastTotal;

    public static double GetCpuUsage()
    {
        string[] cpuLine = File.ReadLines("/proc/stat")
                               .First()
                               .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        long user = long.Parse(cpuLine[1]);
        long nice = long.Parse(cpuLine[2]);
        long system = long.Parse(cpuLine[3]);
        long idle = long.Parse(cpuLine[4]);

        long total = user + nice + system + idle;

        long totalDiff = total - lastTotal;
        long idleDiff = idle - lastIdle;

        lastTotal = total;
        lastIdle = idle;

        if (totalDiff == 0)
        {
            return 0;
        }

        return Math.Round(100.0 * (1.0 - ((double)idleDiff / totalDiff)), 2);
    }
}
