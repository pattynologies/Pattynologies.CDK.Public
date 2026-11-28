namespace Pattynologies.CDK.Public;

internal static class ZohoSmtpEnvironment
{
    internal static Dictionary<string, string> Create(
        SmtpSettings smtp,
        string fromAddress,
        string fromDisplayName,
        string appPasswordSecretArn,
        IReadOnlyDictionary<string, string>? additionalEnvironment
    )
    {
        var environment = new Dictionary<string, string>
        {
            ["ZohoSmtpHost"] = smtp.Host,
            ["ZohoSmtpPort"] = smtp.Port,
            ["ZohoSmtpUser"] = smtp.User,
            ["ZohoSmtpFromAddress"] = fromAddress,
            ["ZohoSmtpFromName"] = fromDisplayName,
            ["ZohoSmtpAppPasswordSecretArn"] = appPasswordSecretArn,
        };

        if (additionalEnvironment is not null)
        {
            foreach (var (key, value) in additionalEnvironment)
            {
                environment[key] = value;
            }
        }

        return environment;
    }
}
