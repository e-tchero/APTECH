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
