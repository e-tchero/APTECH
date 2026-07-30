using System.Collections.Concurrent;

/// <summary>
/// Thread-safe Singleton audit log that tracks execution timing, success flags, and error states
/// for all report generation operations. Implements the Singleton pattern with double-check locking.
/// </summary>
public sealed class AuditLog
{
    // ---- Singleton Implementation ----

    private static readonly Lazy<AuditLog> _instance = new(() => new AuditLog(), LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>
    /// Gets the singleton instance of the <see cref="AuditLog"/>.
    /// Thread-safe by virtue of <see cref="Lazy{T}"/> with ExecutionAndPublication mode.
    /// </summary>
    public static AuditLog Instance => _instance.Value;

    // ---- Audit Data Structures ----

    private readonly ConcurrentBag<AuditEntry> _entries;
    private readonly object _syncRoot = new();

    // ---- Private Constructor (Singleton) ----

    private AuditLog()
    {
        _entries = new ConcurrentBag<AuditEntry>();
    }

    // ---- Public API ----

    /// <summary>
    /// Records a successful report generation operation in the audit log.
    /// </summary>
    /// <param name="reportType">The type of report that was generated.</param>
    /// <param name="elapsedMilliseconds">The execution duration in milliseconds.</param>
    /// <param name="decorators">Comma-separated list of decorators applied (if any).</param>
    public void RecordSuccess(string reportType, long elapsedMilliseconds, string decorators = "None")
    {
        var entry = new AuditEntry
        {
            Timestamp = DateTime.UtcNow,
            ReportType = reportType,
            Success = true,
            ElapsedMs = elapsedMilliseconds,
            Decorators = decorators,
            ErrorMessage = null
        };

        lock (_syncRoot)
        {
            _entries.Add(entry);
        }
    }

    /// <summary>
    /// Records a failed report generation operation in the audit log.
    /// </summary>
    /// <param name="reportType">The type of report that was attempted.</param>
    /// <param name="errorMessage">The error message describing the failure.</param>
    /// <param name="elapsedMilliseconds">The execution duration before failure in milliseconds.</param>
    public void RecordFailure(string reportType, string errorMessage, long elapsedMilliseconds)
    {
        var entry = new AuditEntry
        {
            Timestamp = DateTime.UtcNow,
            ReportType = reportType,
            Success = false,
            ElapsedMs = elapsedMilliseconds,
            Decorators = "N/A",
            ErrorMessage = errorMessage
        };

        lock (_syncRoot)
        {
            _entries.Add(entry);
        }
    }

    /// <summary>
    /// Gets a snapshot of all audit entries recorded so far.
    /// </summary>
    /// <returns>An array of audit entries captured at this point.</returns>
    public AuditEntry[] GetAllEntries()
    {
        lock (_syncRoot)
        {
            return _entries.ToArray();
        }
    }

    /// <summary>
    /// Prints a formatted summary of all audit log entries to the console.
    /// </summary>
    public void PrintSummary()
    {
        var entries = GetAllEntries();

        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    AUDIT LOG SUMMARY                               ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════════════════════╣");

        if (entries.Length == 0)
        {
            Console.WriteLine("║  No audit entries recorded.                                        ║");
        }
        else
        {
            var successCount = entries.Count(e => e.Success);
            var failCount = entries.Count(e => !e.Success);

            Console.WriteLine($"║  Total Operations : {entries.Length,-50} ║");
            Console.WriteLine($"║  Successful       : {successCount,-50} ║");
            Console.WriteLine($"║  Failed           : {failCount,-50} ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  Individual Entries:                                                ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════╣");

            foreach (var entry in entries.OrderBy(e => e.Timestamp))
            {
                var status = entry.Success ? "✅ SUCCESS" : "❌ FAILED";
                Console.WriteLine($"║  [{entry.Timestamp:HH:mm:ss}] {status,-12} | {entry.ReportType,-18} | {entry.ElapsedMs,6}ms ║");
                if (!entry.Success && entry.ErrorMessage != null)
                {
                    Console.WriteLine($"║    Error: {entry.ErrorMessage,-64} ║");
                }
            }
        }

        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();
    }

    // ---- Internal Audit Entry Record ----

    /// <summary>
    /// Represents a single audit log entry capturing the outcome of a report generation operation.
    /// </summary>
    public sealed class AuditEntry
    {
        /// <summary>UTC timestamp when the operation completed.</summary>
        public DateTime Timestamp { get; set; }

        /// <summary>The name of the report type that was generated.</summary>
        public string ReportType { get; set; } = string.Empty;

        /// <summary>Whether the operation succeeded.</summary>
        public bool Success { get; set; }

        /// <summary>Execution duration in milliseconds.</summary>
        public long ElapsedMs { get; set; }

        /// <summary>Decorators applied during this operation.</summary>
        public string Decorators { get; set; } = "None";

        /// <summary>Error message if the operation failed; otherwise null.</summary>
        public string? ErrorMessage { get; set; }
    }
}
