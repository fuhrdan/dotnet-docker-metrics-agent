using Metrics.Shared;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

public sealed class MetricsWorker : BackgroundService
{
    private readonly ILogger<MetricsWorker> logger;
    private readonly HttpClient httpClient;

    public MetricsWorker(ILogger<MetricsWorker> logger)
    {
        this.logger = logger;
        this.httpClient = new HttpClient();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            MetricsSnapshot snapshot = CollectMetrics();

            try
            {
                await httpClient.PostAsJsonAsync(
                    GetApiEndpoint(),
                    snapshot,
                    stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send metrics");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private static MetricsSnapshot CollectMetrics()
    {
        return new MetricsSnapshot
        {
            Hostname = Environment.MachineName,
            TimestampUtc = DateTime.UtcNow,
            CpuUsagePercent = CpuReader.GetCpuUsage(),
            MemoryUsedMb = MemoryReader.GetUsedMemoryMb(),
            MemoryTotalMb = MemoryReader.GetTotalMemoryMb()
        };
    }

    private static string GetApiEndpoint()
    {
        return Environment.GetEnvironmentVariable("METRICS_API_URL")
            ?? "http://localhost:5000/metrics";
    }
}
