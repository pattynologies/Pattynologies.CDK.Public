namespace Pattynologies.CDK.Public;

public sealed class SmtpSettings
{
    public required string Host { get; init; }
    public required string Port { get; init; }
    public required string User { get; init; }
}
