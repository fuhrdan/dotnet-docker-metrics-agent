using System.Globalization;

public static class MemoryReader
{
    public static double GetTotalMemoryMb()
    {
        return ReadMemInfoValue("MemTotal");
    }

    public static double GetUsedMemoryMb()
    {
        double total = ReadMemInfoValue("MemTotal");
        double available = ReadMemInfoValue("MemAvailable");
        return total - available;
    }

    private static double ReadMemInfoValue(string key)
    {
        foreach (string line in File.ReadLines("/proc/meminfo"))
        {
            if (line.StartsWith(key, StringComparison.Ordinal))
            {
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                double kb = double.Parse(parts[1], CultureInfo.InvariantCulture);
                return kb / 1024.0;
            }
        }

        return 0;
    }
}
