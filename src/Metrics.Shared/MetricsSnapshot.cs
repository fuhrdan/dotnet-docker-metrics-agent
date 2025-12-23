namespace Metrics.Shared;

public sealed class MetricsSnapshot
{
    public string Hostname { get; set; } = "";
    public DateTime TimestampUtc { get; set; }

    public double CpuUsagePercent { get; set; }
    public double MemoryUsedMb { get; set; }
    public double MemoryTotalMb { get; set; }
}
