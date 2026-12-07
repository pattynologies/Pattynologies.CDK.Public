using Amazon.CDK;
using Amazon.CDK.AWS.APIGateway;
using Amazon.CDK.AWS.Lambda;
using Amazon.CDK.AWS.SecretsManager;
using Pattynologies.CDK.Constructs;
using Pattynologies.CDK.Public;

namespace Pattynologies.CDK.Public.Examples;

sealed class Program
{
    public static void Main(string[] args)
    {
        var app = new App();
        var stack = new Stack(
            app,
            "EmailExample",
            new StackProps
            {
                Env = new Amazon.CDK.Environment { Region = "eu-west-1" },
            }
        );

        var secret = new Secret(
            stack,
            "ZohoSmtpAppPassword",
            new SecretProps
            {
                SecretName = "EmailExample/Zoho/SmtpAppPassword",
                Description = "Zoho SMTP app password",
            }
        );

        var email = new EmailLambdaConstruct(
            stack,
            new EmailLambdaConstructProps
            {
                AppName = "EmailExample",
                DeploymentEnvironment = DeploymentEnvironment.Development,
                FunctionResourceName = "Contact",
                Handler = "Example::FunctionHandler",
                CodeAssetPath = FindPlaceholderZip(),
                FromAddress = "you@example.com",
                FromDisplayName = "Example",
                Smtp = new SmtpSettings
                {
                    Host = "smtppro.zoho.eu",
                    Port = "587",
                    User = "you@example.com",
                },
                ZohoSmtpAppPasswordSecret = secret,
            }
        );

        var api = new RestApi(stack, "Api", new RestApiProps { RestApiName = "EmailExample" });
        api.Root.AddResource("contact")
            .AddMethod("POST", new LambdaIntegration(email.Function));

        app.Synth();
    }

    /// <summary>
    /// Locates the placeholder Lambda deployment package required to create the
    /// Lambda resource during infrastructure provisioning.
    /// The actual application code is deployed separately in a subsequent step.
    /// </summary>
    /// <returns>The absolute path to the placeholder ZIP deployment package.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the placeholder deployment package cannot be found.
    /// </exception>
    private static string FindPlaceholderZip()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(
                directory.FullName,
                "Pattynologies.CDK",
                "lambda",
                "placeholder.zip"
            );
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not find Pattynologies.CDK/lambda/placeholder.zip.");
    }
}
