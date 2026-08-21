namespace DatabaseSyncWorker.Services
{
    public interface ICustomerSyncService
    {
        Task<CustomerSyncResult> SyncAsync(CancellationToken cancellationToken = default);
    }

    /// <summary>Outcome of one sync run, for logging/observability.</summary>
    public sealed record CustomerSyncResult(int TotalFetched, int Created, int Updated, int Failed);
}
