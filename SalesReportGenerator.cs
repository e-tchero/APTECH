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
