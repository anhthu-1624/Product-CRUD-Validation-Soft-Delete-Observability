using AspNetWeek5.Mvc.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AspNetWeek5.Mvc.HealthChecks;

public class DatabaseHealthCheck : IHealthCheck
{
    private readonly AppDbContext _context;

    public DatabaseHealthCheck(AppDbContext context)
    {
        _context = context;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect = await _context.Database.CanConnectAsync(cancellationToken);
            if (!canConnect)
                return HealthCheckResult.Unhealthy("Không thể kết nối database.");

            var bookCount = await _context.Books
                .IgnoreQueryFilters()
                .CountAsync(cancellationToken);

            return HealthCheckResult.Healthy(
                $"Database OK — {bookCount} books trong hệ thống.");
        }
        catch
        {
            return HealthCheckResult.Unhealthy("Database không khả dụng.");
        }
    }
}