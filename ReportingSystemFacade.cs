using System.Diagnostics;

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
