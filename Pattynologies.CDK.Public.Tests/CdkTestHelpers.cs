using System.Runtime.CompilerServices;
using Amazon.CDK;

namespace Pattynologies.CDK.Public.Tests;

internal static class CdkTestHelpers
{
    internal const string FixtureAppName = "ExampleApp";

    internal static Amazon.CDK.Environment TestEnv { get; } =
        new() { Account = "123456789012", Region = "eu-west-1" };

    [ModuleInitializer]
    internal static void UseCdkWorkingDirectory()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "Makefile")))
            {
                Directory.SetCurrentDirectory(Path.Combine(current.FullName, "infra", "cdk"));
                _ = new App();
                return;
            }

            current = current.Parent;
        }

        throw new InvalidOperationException("Could not locate repository root.");
    }
}
