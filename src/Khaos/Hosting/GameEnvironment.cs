// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace KappaDuck.Khaos.Hosting;

internal sealed class GameEnvironment : IHostEnvironment
{
    private const string BuildKey = "KappaDuck.Khaos.Environment";
    private const string DotnetPrefix = "DOTNET_";
    private const string Key = "environment";

    internal const string KhaosPrefix = "KHAOS_";

    private GameEnvironment(string name, string contentRoot)
    {
        ApplicationName = Assembly.GetEntryAssembly()?.GetName().Name ?? string.Empty;
        ContentRootPath = contentRoot;
        EnvironmentName = name;
    }

    public string ApplicationName { get; set; }

    public IFileProvider ContentRootFileProvider
    {
        get => field ??= new PhysicalFileProvider(ContentRootPath);
        set;
    }

    public string ContentRootPath { get; set; }

    public string EnvironmentName { get; set; }

    internal static GameEnvironment Resolve(string[] args, string contentRoot)
    {
        IConfigurationRoot root = new ConfigurationBuilder()
            .AddEnvironmentVariables(DotnetPrefix)
            .AddEnvironmentVariables(KhaosPrefix)
            .AddCommandLine(args)
            .Build();

        string? environment = root[Key];

        if (environment is not null && string.IsNullOrWhiteSpace(environment))
            throw new OptionsValidationException(Options.DefaultName, typeof(IHostEnvironment), ["The environment name is empty. Name one, such as --environment Staging, or leave it out for Production"]);

        return new GameEnvironment(environment ?? BuiltEnvironment(), contentRoot);

        static string BuiltEnvironment() => AppContext.GetData(BuildKey) as string ?? Environments.Production;
    }
}
