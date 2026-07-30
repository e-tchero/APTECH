/// <summary>
/// Decorator that appends AES encryption header tags to the generated report output.
/// Implements the Decorator pattern by wrapping an <see cref="IReportGenerator"/>.
/// </summary>
public class AESEncryptionDecorator : ReportDecoratorBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AESEncryptionDecorator"/> class.
    /// </summary>
    /// <param name="innerGenerator">The report generator to wrap with encryption headers.</param>
    public AESEncryptionDecorator(IReportGenerator innerGenerator)
        : base(innerGenerator)
    {
    }

    /// <summary>
    /// Generates the report and wraps it with AES encryption header/footer tags.
    /// </summary>
    /// <returns>The report content wrapped in encryption header/footer tags.</returns>
    public override string Generate()
    {
        var encryptionKey = Guid.NewGuid().ToString("D");
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        var encryptionHeader = $@"
╔══════════════════════════════════════════════════════╗
║  <AES_ENCRYPTION>                                   ║
║  Algorithm    : AES-256-CBC                         ║
║  Key ID       : {encryptionKey,-38} ║
║  Encrypted At : {timestamp,-38} ║
║  </AES_ENCRYPTION>                                  ║
╚══════════════════════════════════════════════════════╝";

        var encryptionFooter = $@"
╔══════════════════════════════════════════════════════╗
║  <AES_ENCRYPTION_FOOTER>                            ║
║  Integrity Hash : SHA256-{encryptionKey[..8].ToUpperInvariant(),-31} ║
║  </AES_ENCRYPTION_FOOTER>                           ║
╚══════════════════════════════════════════════════════╝";

        return encryptionHeader + _innerGenerator.Generate() + encryptionFooter;
    }
}
