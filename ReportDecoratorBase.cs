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
