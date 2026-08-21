using DatabaseSyncWorker.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DatabaseSyncWorker
{
    /// <summary>
    /// Runs the customer sync immediately on startup, then repeats on a configurable interval
    /// (Sync:IntervalMinutes, default 60) until the host shuts down.
    /// </summary>
    public sealed class Worker(
        IServiceScopeFactory scopeFactory,
        IOptions<SyncOptions> syncOptions,
        ILogger<Worker> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var interval = TimeSpan.FromMinutes(Math.Max(1, syncOptions.Value.IntervalMinutes));
            logger.LogInformation("Database sync worker starting. Interval: {Interval}.", interval);

            while (!stoppingToken.IsCancellationRequested)
            {
                await RunSyncAsync(stoppingToken);

                try
                {
                    await Task.Delay(interval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private async Task RunSyncAsync(CancellationToken cancellationToken)
        {
            // ICustomerRepository/ApplicationDbContext are scoped, but this Worker is a
            // singleton — a fresh scope per run keeps the DbContext lifetime correct.
            using var scope = scopeFactory.CreateScope();
            var syncService = scope.ServiceProvider.GetRequiredService<ICustomerSyncService>();

            logger.LogInformation("Customer sync run starting at {Time}.", DateTimeOffset.Now);
            try
            {
                await syncService.SyncAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Swallow so one bad run doesn't take the whole host down — it'll retry
                // on the next interval.
                logger.LogError(ex, "Customer sync run failed unexpectedly.");
            }
        }
    }
}
