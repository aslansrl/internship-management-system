using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using TaskBoard.Web.Data;

namespace TaskBoard.Web.Health;

public sealed class DatabaseHealthCheck(
    TaskBoardDbContext dbContext) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            bool canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);

            return canConnect
                ? HealthCheckResult.Healthy("Veritabanı bağlantısı kullanılabilir.")
                : HealthCheckResult.Unhealthy("Veritabanına bağlanılamadı.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy(
                "Veritabanı sağlık kontrolü başarısız oldu.",
                exception);
        }
    }
}
