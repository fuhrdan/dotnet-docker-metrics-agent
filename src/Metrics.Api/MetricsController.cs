using Metrics.Shared;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("metrics")]
public sealed class MetricsController : ControllerBase
{
    private static readonly List<MetricsSnapshot> snapshots = new();

    [HttpPost]
    public IActionResult Post(MetricsSnapshot snapshot)
    {
        snapshots.Add(snapshot);
        return Accepted();
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(snapshots);
    }
}
