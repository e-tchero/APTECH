using System.Diagnostics;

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
