using Pattynologies.CDK.Constructs;

namespace Pattynologies.CDK.Public;

public class EmailLambdaConstructProps : BaseConstructProps
{
    protected override string ConstructName => "Email";

    public override string ConstructId =>
        $"{ConstructName}-{FunctionResourceName}-Construct-{DeploymentEnvironment.Name}";

    public required string FunctionResourceName { get; init; }
    public required string Handler { get; init; }
    public required string CodeAssetPath { get; init; }
    public required string FromAddress { get; init; }
    public required string FromDisplayName { get; init; }
    public required ISecret ZohoSmtpAppPasswordSecret { get; init; }
    public required SmtpSettings Smtp { get; init; }
    public IReadOnlyDictionary<string, string>? AdditionalEnvironment { get; init; }
}
