/// <summary>
/// Generates a user activity and registration report.
/// Discovered dynamically by the Reflection Engine via [ReportMetadata] attribute.
/// </summary>
[ReportMetadata("UserReport", "2.1.0")]
public class UserReportGenerator : IReportGenerator
{
    public string ReportType => "UserReport";

    public string Generate()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        return $@"
╔══════════════════════════════════════════════════════╗
║              USER ACTIVITY REPORT                   ║
╠══════════════════════════════════════════════════════╣
║ Generated At : {timestamp,-33} ║
║------------------------------------------------------║
║ Total Registered Users : 45,892                     ║
║ Active Users (30d)      : 28,341                    ║
║ New Users (Today)       : 347                       ║
║------------------------------------------------------║
║ Role Distribution:                                   ║
║   Admin    :   42                                   ║
║   Manager  :  1,203                                 ║
║   Editor   :  4,567                                 ║
║   Viewer   : 40,080                                 ║
║------------------------------------------------------║
║ Engagement Rate : 61.7%                             ║
╚══════════════════════════════════════════════════════╝";
    }
}
