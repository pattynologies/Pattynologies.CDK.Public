using Pattynologies.CDK.Constructs;

namespace Pattynologies.CDK.Public;

public class EmailLambdaConstruct : BaseConstruct<EmailLambdaConstructProps>
{
    public Function Function { get; }
    public ISecret ZohoSmtpAppPasswordSecret { get; }

    public EmailLambdaConstruct(Construct scope, EmailLambdaConstructProps props)
        : base(scope, props)
    {
        ZohoSmtpAppPasswordSecret = props.ZohoSmtpAppPasswordSecret;

        var environment = ZohoSmtpEnvironment.Create(
            props.Smtp,
            props.FromAddress,
            props.FromDisplayName,
            ZohoSmtpAppPasswordSecret.SecretArn,
            props.AdditionalEnvironment
        );

        Function = new Function(
            this,
            props.GetResourceIdentifier(props.FunctionResourceName),
            new FunctionProps
            {
                FunctionName = GetUniqueApiName(props.FunctionResourceName),
                Handler = props.Handler,
                Code = Code.FromAsset(props.CodeAssetPath),
                Runtime = Runtime.DOTNET_10,
                Timeout = Duration.Seconds(30),
                MemorySize = 256,
                Environment = environment,
            }
        );

        ZohoSmtpAppPasswordSecret.GrantRead(Function);
    }
}
