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
