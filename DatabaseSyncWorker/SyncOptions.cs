namespace DatabaseSyncWorker
{
    public sealed class SyncOptions
    {
        public const string SectionName = "Sync";

        /// <summary>How often to re-run the sync. A run also happens immediately at startup.</summary>
        public int IntervalMinutes { get; set; } = 60;
    }
}
