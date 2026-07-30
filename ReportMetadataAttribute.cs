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
