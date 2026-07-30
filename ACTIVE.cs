// ============================================================================
//  ENTERPRISE DYNAMIC PLUGIN ORCHESTRATOR
//  Architectural Challenge: Reflection, Factory+Strategy, Decorator,
//  Facade & Singleton Patterns Demonstration
// ============================================================================
//  ACTIVE.CS — Single compiled submission file
// ============================================================================

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;

// ═══════════════════════════════════════════════════════════════════════════
//  1. STRATEGY INTERFACE
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Defines the contract for all report generators in the dynamic plugin system.
/// Acts as the Strategy interface in the Strategy pattern.
/// </summary>
public interface IReportGenerator
{
    /// <summary>
    /// Gets the human-readable name of the report type.
    /// </summary>
    string ReportType { get; }

    /// <summary>
    /// Generates the content of the report.
    /// </summary>
    /// <returns>A string containing the generated report content.</returns>
    string Generate();
}

// ═══════════════════════════════════════════════════════════════════════════
//  2. CUSTOM ATTRIBUTE
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Custom attribute used to decorate report generator classes with metadata.
/// Enables the Reflection Engine to discover and identify report plugins at runtime.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class ReportMetadataAttribute : Attribute
{
    /// <summary>
    /// Gets the display name of the report generator.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the version string of the report generator.
    /// </summary>
    public string Version { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportMetadataAttribute"/> class.
    /// </summary>
    /// <param name="name">The display name of the report.</param>
    /// <param name="version">The version string of the report generator.</param>
    public ReportMetadataAttribute(string name, string version)
    {
        Name = name;
        Version = version;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  3. CONCRETE STRATEGY: SalesReportGenerator
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Generates a quarterly sales performance report.
/// Discovered dynamically by the Reflection Engine via [ReportMetadata] attribute.
/// </summary>
[ReportMetadata("SalesReport", "1.0.0")]
public class SalesReportGenerator : IReportGenerator
{
    public string ReportType => "SalesReport";

    public string Generate()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        return $@"
╔══════════════════════════════════════════════════════╗
║             QUARTERLY SALES REPORT                  ║
╠══════════════════════════════════════════════════════╣
║ Generated At : {timestamp,-33} ║
║------------------------------------------------------║
║ Q1 Revenue  : $1,245,000.00                         ║
║ Q2 Revenue  : $1,398,500.00                         ║
║ Q3 Revenue  : $1,567,200.00                         ║
║ Q4 Revenue  : $1,823,900.00                         ║
║------------------------------------------------------║
║ Total       : $6,034,600.00                         ║
║ Growth Rate : +12.4% YoY                            ║
╚══════════════════════════════════════════════════════╝";
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  4. CONCRETE STRATEGY: InventoryReportGenerator
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Generates an inventory stock status report.
/// Discovered dynamically by the Reflection Engine via [ReportMetadata] attribute.
/// </summary>
[ReportMetadata("InventoryReport", "1.2.0")]
public class InventoryReportGenerator : IReportGenerator
{
    public string ReportType => "InventoryReport";

    public string Generate()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        return $@"
╔══════════════════════════════════════════════════════╗
║             INVENTORY STOCK REPORT                  ║
╠══════════════════════════════════════════════════════╣
║ Generated At : {timestamp,-33} ║
║------------------------------------------------------║
║ Product          │  In Stock  │  Reorder Level      ║
║------------------------------------------------------║
║ Laptop Pro X1    │    234     │     50              ║
║ Wireless Mouse   │   1,567    │    200              ║
║ Mechanical KB    │    89      │     75    * LOW     ║
║ 27"" Monitor      │    412     │    100              ║
║ USB-C Hub        │    56      │     80    * LOW     ║
║------------------------------------------------------║
║ Total SKUs : 5  |  Low Stock Alert : 2              ║
╚══════════════════════════════════════════════════════╝";
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  5. CONCRETE STRATEGY: UserReportGenerator
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Generates a user activity and registration report.
/// Discovered dynamically by the Reflection Engine via [ReportMetadata] attribute.
/// </summary>
[ReportMetadata("UserReport", "2.1.0")]
public class UserReportGenerator : IReportGenerator
{
    public string ReportType => "UserReport";

    public string Generate()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        return $@"
╔══════════════════════════════════════════════════════╗
║              USER ACTIVITY REPORT                   ║
╠══════════════════════════════════════════════════════╣
║ Generated At : {timestamp,-33} ║
║------------------------------------------------------║
║ Total Registered Users : 45,892                     ║
║ Active Users (30d)      : 28,341                    ║
║ New Users (Today)       : 347                       ║
║------------------------------------------------------║
║ Role Distribution:                                   ║
║   Admin    :   42                                   ║
║   Manager  :  1,203                                 ║
║   Editor   :  4,567                                 ║
║   Viewer   : 40,080                                 ║
║------------------------------------------------------║
║ Engagement Rate : 61.7%                             ║
╚══════════════════════════════════════════════════════╝";
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  6. REFLECTION ENGINE
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Reflection Engine that scans the current runtime execution context for any class
/// implementing the <see cref="IReportGenerator"/> interface and decorated with
/// the <see cref="ReportMetadataAttribute"/> custom attribute.
/// </summary>
public static class ReflectionEngine
{
    /// <summary>
    /// Discovers all report generator types in the calling assembly.
    /// </summary>
    /// <returns>
    /// A dictionary mapping report names (from [ReportMetadata]) to their corresponding <see cref="Type"/>.
    /// </returns>
    public static Dictionary<string, Type> DiscoverReportGenerators()
    {
        var reportTypes = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

        // Scan the entry assembly for all types that implement IReportGenerator
        var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetCallingAssembly();

        foreach (var type in assembly.GetTypes())
        {
            // Skip abstract types and interfaces
            if (type.IsAbstract || type.IsInterface)
                continue;

            // Check if the type implements IReportGenerator
            if (!typeof(IReportGenerator).IsAssignableFrom(type))
                continue;

            // Check for the ReportMetadata attribute
            var metadataAttr = type.GetCustomAttribute<ReportMetadataAttribute>();
            if (metadataAttr == null)
                continue;

            // Add to the dictionary, warn on duplicates
            if (!reportTypes.TryAdd(metadataAttr.Name, type))
            {
                Console.WriteLine($"[ReflectionEngine] Warning: Duplicate report name '{metadataAttr.Name}' " +
                                  $"found in {type.FullName}. Keeping first registration.");
            }
            else
            {
                Console.WriteLine($"[ReflectionEngine] Discovered: '{metadataAttr.Name}' " +
                                  $"(v{metadataAttr.Version}) -> {type.FullName}");
            }
        }

        Console.WriteLine($"[ReflectionEngine] Discovery complete. Found {reportTypes.Count} report generator(s).\n");
        return reportTypes;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  7. FACTORY + STRATEGY
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Factory class that dynamically maps discovered report types from the Reflection Engine
/// and instantiates the correct report generator strategy based on user input.
/// Implements the Factory Method + Strategy patterns.
/// </summary>
public class ReportFactory
{
    private readonly Dictionary<string, Type> _reportTypes;
    private readonly Dictionary<string, string> _reportVersions;

    /// <summary>
    /// Gets the list of available report types discovered at runtime.
    /// </summary>
    public IReadOnlyDictionary<string, string> AvailableReports =>
        new Dictionary<string, string>(_reportVersions);

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportFactory"/> class.
    /// Uses the <see cref="ReflectionEngine"/> to discover all available report generators.
    /// </summary>
    public ReportFactory()
    {
        _reportTypes = ReflectionEngine.DiscoverReportGenerators();
        _reportVersions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // Build a version lookup from the metadata
        foreach (var kvp in _reportTypes)
        {
            var attr = kvp.Value.GetCustomAttributes(typeof(ReportMetadataAttribute), false)
                        .Cast<ReportMetadataAttribute>()
                        .FirstOrDefault();
            if (attr != null)
            {
                _reportVersions[kvp.Key] = attr.Version;
            }
        }
    }

    /// <summary>
    /// Creates an instance of the specified report generator type.
    /// </summary>
    /// <param name="reportType">The name of the report type to create.</param>
    /// <returns>An instance of <see cref="IReportGenerator"/> for the requested report type.</returns>
    /// <exception cref="ArgumentException">Thrown when the report type is not found.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the report type cannot be instantiated.</exception>
    public IReportGenerator CreateReport(string reportType)
    {
        if (string.IsNullOrWhiteSpace(reportType))
            throw new ArgumentException("Report type cannot be null or empty.", nameof(reportType));

        if (!_reportTypes.TryGetValue(reportType, out var type))
        {
            var available = string.Join(", ", _reportTypes.Keys);
            throw new ArgumentException(
                $"Report type '{reportType}' not found. Available types: {available}");
        }

        try
        {
            var instance = Activator.CreateInstance(type) as IReportGenerator;
            if (instance == null)
            {
                throw new InvalidOperationException(
                    $"Failed to create instance of report type '{reportType}'.");
            }
            return instance;
        }
        catch (MissingMethodException ex)
        {
            throw new InvalidOperationException(
                $"Report type '{reportType}' is missing a parameterless constructor.", ex);
        }
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  8. DECORATOR BASE
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Abstract base class for report decorators in the Decorator pattern.
/// Wraps an <see cref="IReportGenerator"/> instance and delegates to it,
/// allowing subclasses to add additional behavior dynamically.
/// </summary>
public abstract class ReportDecoratorBase : IReportGenerator
{
    /// <summary>
    /// The wrapped report generator instance.
    /// </summary>
    protected readonly IReportGenerator _innerGenerator;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportDecoratorBase"/> class.
    /// </summary>
    /// <param name="innerGenerator">The report generator to wrap and enhance.</param>
    /// <exception cref="ArgumentNullException">Thrown if innerGenerator is null.</exception>
    protected ReportDecoratorBase(IReportGenerator innerGenerator)
    {
        _innerGenerator = innerGenerator ?? throw new ArgumentNullException(nameof(innerGenerator));
    }

    /// <summary>
    /// Delegates the report type to the inner generator.
    /// </summary>
    public virtual string ReportType => _innerGenerator.ReportType;

    /// <summary>
    /// Calls the inner generator's Generate method and wraps it with additional behavior.
    /// </summary>
    /// <returns>The enhanced report content as a string.</returns>
    public abstract string Generate();
}

// ═══════════════════════════════════════════════════════════════════════════
//  9. PDF WATERMARK DECORATOR
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Decorator that appends PDF-style watermark metadata to the generated report output.
/// Implements the Decorator pattern by wrapping an <see cref="IReportGenerator"/>.
/// </summary>
public class PDFWatermarkDecorator : ReportDecoratorBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PDFWatermarkDecorator"/> class.
    /// </summary>
    /// <param name="innerGenerator">The report generator to wrap with watermark functionality.</param>
    public PDFWatermarkDecorator(IReportGenerator innerGenerator)
        : base(innerGenerator)
    {
    }

    /// <summary>
    /// Generates the report and appends PDF watermark metadata.
    /// </summary>
    /// <returns>The report content with a watermark footer appended.</returns>
    public override string Generate()
    {
        var watermarkId = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        var watermark = $@"
╔══════════════════════════════════════════════════════╗
║  [PDF WATERMARK PROTECTED]                         ║
║  Document ID  : {watermarkId,-37} ║
║  Timestamp    : {timestamp,-37} ║
║  Status       : CONFIDENTIAL - DO NOT DISTRIBUTE    ║
╚══════════════════════════════════════════════════════╝";

        return _innerGenerator.Generate() + watermark;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 10. AES ENCRYPTION DECORATOR
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Decorator that appends AES encryption header tags to the generated report output.
/// Implements the Decorator pattern by wrapping an <see cref="IReportGenerator"/>.
/// </summary>
public class AESEncryptionDecorator : ReportDecoratorBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AESEncryptionDecorator"/> class.
    /// </summary>
    /// <param name="innerGenerator">The report generator to wrap with encryption headers.</param>
    public AESEncryptionDecorator(IReportGenerator innerGenerator)
        : base(innerGenerator)
    {
    }

    /// <summary>
    /// Generates the report and wraps it with AES encryption header/footer tags.
    /// </summary>
    /// <returns>The report content wrapped in encryption header/footer tags.</returns>
    public override string Generate()
    {
        var encryptionKey = Guid.NewGuid().ToString("D");
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        var encryptionHeader = $@"
╔══════════════════════════════════════════════════════╗
║  <AES_ENCRYPTION>                                   ║
║  Algorithm    : AES-256-CBC                         ║
║  Key ID       : {encryptionKey,-38} ║
║  Encrypted At : {timestamp,-38} ║
║  </AES_ENCRYPTION>                                  ║
╚══════════════════════════════════════════════════════╝";

        var encryptionFooter = $@"
╔══════════════════════════════════════════════════════╗
║  <AES_ENCRYPTION_FOOTER>                            ║
║  Integrity Hash : SHA256-{encryptionKey[..8].ToUpperInvariant(),-31} ║
║  </AES_ENCRYPTION_FOOTER>                           ║
╚══════════════════════════════════════════════════════╝";

        return encryptionHeader + _innerGenerator.Generate() + encryptionFooter;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 11. SINGLETON AUDIT LOG
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Thread-safe Singleton audit log that tracks execution timing, success flags, and error states
/// for all report generation operations. Implements the Singleton pattern.
/// </summary>
public sealed class AuditLog
{
    // ---- Singleton Implementation (Lazy<T> with thread safety) ----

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

// ═══════════════════════════════════════════════════════════════════════════
// 12. FACADE
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Facade class that wraps the entire report generation lifecycle into a single simplified interface.
/// Internally orchestrates: Reflection Discovery → Factory Creation → Decorator Wrapping → Execution.
/// Implements the Facade pattern.
/// </summary>
public class ReportingSystemFacade
{
    private readonly ReportFactory _factory;
    private readonly AuditLog _auditLog;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportingSystemFacade"/> class.
    /// </summary>
    public ReportingSystemFacade()
    {
        _factory = new ReportFactory();
        _auditLog = AuditLog.Instance;
    }

    /// <summary>
    /// Gets a read-only dictionary of available report types and their versions.
    /// </summary>
    public IReadOnlyDictionary<string, string> AvailableReports => _factory.AvailableReports;

    /// <summary>
    /// Generates an enhanced report by orchestrating the full lifecycle:
    /// Reflection Discovery → Factory Creation → Decorator Wrapping → Execution
    /// </summary>
    /// <param name="reportType">The name of the report type to generate.</param>
    /// <param name="encrypt">If true, wraps the report with AES encryption headers.</param>
    /// <param name="watermark">If true, wraps the report with PDF watermark metadata.</param>
    /// <returns>The generated enhanced report content as a string.</returns>
    /// <exception cref="ArgumentException">Thrown when the report type is not found.</exception>
    public string GenerateEnhancedReport(string reportType, bool encrypt, bool watermark)
    {
        var stopwatch = Stopwatch.StartNew();
        var decoratorsApplied = new List<string>();

        try
        {
            // --- Step 1: Factory Creation ---
            // (Reflection Discovery happens inside the ReportFactory constructor)
            IReportGenerator generator = _factory.CreateReport(reportType);

            // --- Step 2: Decorator Wrapping ---
            // Apply decorators in the correct order (inner decorators first, outer last)
            if (watermark)
            {
                generator = new PDFWatermarkDecorator(generator);
                decoratorsApplied.Add("PDFWatermark");
            }

            if (encrypt)
            {
                generator = new AESEncryptionDecorator(generator);
                decoratorsApplied.Add("AESEncryption");
            }

            // --- Step 3: Execution ---
            string result = generator.Generate();

            stopwatch.Stop();

            // --- Step 4: Audit Logging ---
            _auditLog.RecordSuccess(
                reportType,
                stopwatch.ElapsedMilliseconds,
                decoratorsApplied.Count > 0 ? string.Join(", ", decoratorsApplied) : "None");

            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            // Record the failure in the audit log
            _auditLog.RecordFailure(reportType, ex.Message, stopwatch.ElapsedMilliseconds);

            // Re-throw the exception with additional context
            throw new InvalidOperationException(
                $"Report generation failed for '{reportType}': {ex.Message}", ex);
        }
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 13. PROGRAM — ENTRY POINT & DEMONSTRATION
// ═══════════════════════════════════════════════════════════════════════════

/// <summary>
/// Entry point for the Enterprise Dynamic Plugin Orchestrator demonstration.
/// Showcases the complete architecture:
///   Reflection Discovery → Factory Creation → Decorator Wrapping → Execution
///   with Singleton Audit Log tracking.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     ENTERPRISE DYNAMIC PLUGIN ORCHESTRATOR                         ║");
        Console.WriteLine("║     Design Pattern Demonstration                                  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        // =========================================================================
        // PHASE 1: Reflection Discovery (happens automatically in Facade/Factory)
        // =========================================================================
        Console.WriteLine("► PHASE 1: Reflection Engine — Scanning for IReportGenerator plugins...\n");

        // Initialize the Facade (triggers Reflection Discovery via ReportFactory → ReflectionEngine)
        var facade = new ReportingSystemFacade();

        Console.WriteLine("► Available Report Types Discovered:");
        foreach (var report in facade.AvailableReports)
        {
            Console.WriteLine($"   • {report.Key} (v{report.Value})");
        }
        Console.WriteLine();

        // =========================================================================
        // PHASE 2: Demonstrate various report generation scenarios
        // =========================================================================
        Console.WriteLine("► PHASE 2: Report Generation Demonstrations\n");

        // --- Scenario 1: Sales Report — No enhancements ---
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        Console.WriteLine("  SCENARIO 1: SalesReport — No Decorators");
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        ExecuteAndPrint(facade, "SalesReport", encrypt: false, watermark: false);

        // --- Scenario 2: Inventory Report — With Watermark ---
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        Console.WriteLine("  SCENARIO 2: InventoryReport — With PDF Watermark Decorator");
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        ExecuteAndPrint(facade, "InventoryReport", encrypt: false, watermark: true);

        // --- Scenario 3: User Report — With Encryption ---
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        Console.WriteLine("  SCENARIO 3: UserReport — With AES Encryption Decorator");
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        ExecuteAndPrint(facade, "UserReport", encrypt: true, watermark: false);

        // --- Scenario 4: Sales Report — Both Enhancements ---
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        Console.WriteLine("  SCENARIO 4: SalesReport — Both Watermark + Encryption");
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        ExecuteAndPrint(facade, "SalesReport", encrypt: true, watermark: true);

        // --- Scenario 5: Invalid report type (error handling) ---
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        Console.WriteLine("  SCENARIO 5: InvalidReport — Error Handling Demonstration");
        Console.WriteLine("────────────────────────────────────────────────────────────────────────");
        try
        {
            facade.GenerateEnhancedReport("InvalidReport", encrypt: false, watermark: false);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ⚠ Expected error caught: {ex.Message}");
        }
        Console.WriteLine();

        // =========================================================================
        // PHASE 3: Singleton Audit Log Summary
        // =========================================================================
        Console.WriteLine("► PHASE 3: Singleton Audit Log — Execution Summary\n");

        var auditLog = AuditLog.Instance;
        auditLog.PrintSummary();

        // =========================================================================
        // PHASE 4: Thread Safety Demonstration
        // =========================================================================
        Console.WriteLine("► PHASE 4: Thread Safety Demonstration (Parallel Requests)\n");

        var parallelStopwatch = Stopwatch.StartNew();
        var threads = new List<Thread>();

        for (int i = 0; i < 5; i++)
        {
            var thread = new Thread(() =>
            {
                try
                {
                    var localFacade = new ReportingSystemFacade();
                    localFacade.GenerateEnhancedReport("SalesReport", encrypt: true, watermark: true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  [Thread] Error: {ex.Message}");
                }
            });
            thread.Start();
            threads.Add(thread);
        }

        // Wait for all threads to complete
        foreach (var t in threads)
        {
            t.Join();
        }
        parallelStopwatch.Stop();

        Console.WriteLine($"  All 5 parallel threads completed in {parallelStopwatch.ElapsedMilliseconds}ms\n");

        // Print the final audit log (should now include parallel entries)
        auditLog.PrintSummary();

        // =========================================================================
        // Summary
        // =========================================================================
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMONSTRATION COMPLETE                                            ║");
        Console.WriteLine("║                                                                     ║");
        Console.WriteLine("║  Design Patterns Demonstrated:                                     ║");
        Console.WriteLine("║  • Reflection  — Runtime discovery of IReportGenerator plugins     ║");
        Console.WriteLine("║  • Strategy    — Polymorphic report generation behavior            ║");
        Console.WriteLine("║  • Factory     — Dynamic instantiation via discovered types        ║");
        Console.WriteLine("║  • Decorator   — PDFWatermark + AESEncryption wrappers            ║");
        Console.WriteLine("║  • Facade      — Unified GenerateEnhancedReport() interface       ║");
        Console.WriteLine("║  • Singleton   — Thread-safe AuditLog with Lazy<T>                ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════╝");

        try
        {
            Console.Write("\nPress any key to exit...");
            Console.ReadKey(intercept: true);
        }
        catch (InvalidOperationException)
        {
            // Ignore - stdin may be redirected in CI/test environments
        }
    }

    /// <summary>
    /// Helper method that executes a report and prints it with timing info.
    /// </summary>
    static void ExecuteAndPrint(ReportingSystemFacade facade, string reportType, bool encrypt, bool watermark)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            string result = facade.GenerateEnhancedReport(reportType, encrypt, watermark);
            sw.Stop();

            Console.WriteLine(result);
            Console.WriteLine($"  ▶ Generated in {sw.ElapsedMilliseconds}ms\n");
        }
        catch (Exception ex)
        {
            sw.Stop();
            Console.WriteLine($"  ✘ Failed: {ex.Message}");
        }
    }
}
