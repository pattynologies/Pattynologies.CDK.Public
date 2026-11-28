using Amazon.CDK;
using Amazon.CDK.Assertions;
using Amazon.CDK.AWS.SecretsManager;
using Pattynologies.CDK.Constructs;
using Pattynologies.CDK.Public;
using Xunit;

namespace Pattynologies.CDK.Public.Tests;

public class EmailLambdaConstructTests
{
    [Fact]
    public void EmailLambdaConstruct_UsesInjectedZohoSecret()
    {
        var app = new App();
        var stack = new Stack(app, "TestStack", new StackProps { Env = CdkTestHelpers.TestEnv });
        var secret = new Secret(
            stack,
            "Zoho",
            new SecretProps { SecretName = "ExampleApp/Zoho/SmtpAppPassword/Development" }
        );

        _ = new EmailLambdaConstruct(
            stack,
            new EmailLambdaConstructProps
            {
                AppName = CdkTestHelpers.FixtureAppName,
                DeploymentEnvironment = DeploymentEnvironment.Development,
                FunctionResourceName = "Contact",
                Handler = "Example::FunctionHandler",
                CodeAssetPath = LambdaAssetPaths.PlaceholderZip,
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

        var template = Template.FromStack(stack);

        template.ResourceCountIs("AWS::Lambda::Function", 1);
        template.ResourceCountIs("AWS::SecretsManager::Secret", 1);
        template.ResourceCountIs("AWS::Lambda::Url", 0);
        template.ResourceCountIs("AWS::ApiGateway::RestApi", 0);
        template.HasResourceProperties(
            "AWS::Lambda::Function",
            new Dictionary<string, object>
            {
                ["FunctionName"] = "ExampleApp-Contact-Api-Development",
                ["Runtime"] = "dotnet10",
                ["Handler"] = "Example::FunctionHandler",
                ["Environment"] = Match.ObjectLike(
                    new Dictionary<string, object>
                    {
                        ["Variables"] = Match.ObjectLike(
                            new Dictionary<string, object>
                            {
                                ["ZohoSmtpHost"] = "smtppro.zoho.eu",
                                ["ZohoSmtpPort"] = "587",
                                ["ZohoSmtpUser"] = "you@example.com",
                                ["ZohoSmtpFromAddress"] = "you@example.com",
                                ["ZohoSmtpFromName"] = "Example",
                            }
                        ),
                    }
                ),
            }
        );
    }
}
