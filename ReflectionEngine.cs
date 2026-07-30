using System.Reflection;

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
