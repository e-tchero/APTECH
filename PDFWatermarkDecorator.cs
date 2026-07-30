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
