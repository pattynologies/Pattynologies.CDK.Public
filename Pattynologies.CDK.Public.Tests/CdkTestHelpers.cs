using System.IO.Compression;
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
        if (!TryUseMakefileWorkingDirectory() && !TryUseSiblingCheckoutWorkingDirectory())
        {
            _ = new App();
        }

        EnsureLambdaPlaceholderFixture();
    }

    private static bool TryUseMakefileWorkingDirectory()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (
                File.Exists(Path.Combine(current.FullName, "Makefile"))
                && Directory.Exists(Path.Combine(current.FullName, "infra", "cdk"))
            )
            {
                Directory.SetCurrentDirectory(Path.Combine(current.FullName, "infra", "cdk"));
                _ = new App();
                return true;
            }

            current = current.Parent;
        }

        return false;
    }

    private static bool TryUseSiblingCheckoutWorkingDirectory()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (ContainsCdkCheckout(current))
            {
                Directory.SetCurrentDirectory(current.FullName);
                _ = new App();
                return true;
            }

            current = current.Parent;
        }

        return false;
    }

    private static bool ContainsCdkCheckout(DirectoryInfo directory)
    {
        try
        {
            foreach (var child in directory.EnumerateDirectories())
            {
                if (IsCdkCheckoutName(child.Name))
                {
                    return true;
                }
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }

        return false;
    }

    private static bool IsCdkCheckoutName(string name)
    {
        if (name.Equals("Pattynologies.CDK", StringComparison.Ordinal))
        {
            return true;
        }

        const string prefix = "Pattynologies.CDK.";
        if (!name.StartsWith(prefix, StringComparison.Ordinal) || name.Length == prefix.Length)
        {
            return false;
        }

        return !name.AsSpan(prefix.Length).Contains('.');
    }

    private static void EnsureLambdaPlaceholderFixture()
    {
        var relative = Path.Combine("Pattynologies.CDK", "lambda", "placeholder.zip");
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, relative)))
            {
                return;
            }

            current = current.Parent;
        }

        var fixturePath = Path.Combine(Directory.GetCurrentDirectory(), relative);
        var directory = Path.GetDirectoryName(fixturePath);
        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
        }

        using var archive = ZipFile.Open(fixturePath, ZipArchiveMode.Create);
        var entry = archive.CreateEntry("index.js");
        using var writer = new StreamWriter(entry.Open());
        writer.Write("exports.handler = async () => ({ statusCode: 200, body: \"\" });\n");
    }
}
