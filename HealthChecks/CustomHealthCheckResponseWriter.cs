using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace AspNetWeek5.Mvc.HealthChecks;

public static class CustomHealthCheckResponseWriter
{
    public static async Task WriteResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json; charset=utf-8";

        var result = new
        {
            status        = report.Status.ToString(),
            totalDuration = report.TotalDuration.TotalMilliseconds + "ms",
            checks        = report.Entries.Select(e => new
            {
                name        = e.Key,
                status      = e.Value.Status.ToString(),
                duration    = e.Value.Duration.TotalMilliseconds + "ms",
                description = e.Value.Description ?? "OK"
            })
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(result, new JsonSerializerOptions
            {
                WriteIndented = true
            }));
    }
}