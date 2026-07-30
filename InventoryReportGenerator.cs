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
