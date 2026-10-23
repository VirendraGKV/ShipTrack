using Microsoft.Extensions.Diagnostics.HealthChecks;
using ShipTrack.Infrastructure.Data;

namespace ShipTrack.API.HealthChecks
{
    public sealed class DatabaseHealthCheck : IHealthCheck
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public DatabaseHealthCheck(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var dbContext = scope.ServiceProvider
                    .GetRequiredService<ShipTrackDbContext>();

                var canConnect = await dbContext.Database
                    .CanConnectAsync(cancellationToken);

                if (canConnect)
                {
                    return HealthCheckResult.Healthy(
                        "Database connection is available.");
                }

                return HealthCheckResult.Unhealthy(
                    "Database connection is unavailable.");

            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception)
            {
                // Do not expose connection strings or internal exception details.
                return HealthCheckResult.Unhealthy(
                    "Database health check failed.");
            }
        }
    }
}
