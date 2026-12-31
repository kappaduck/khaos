// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Validators;
using Perfolizer.Horology;
using System.Reflection;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly)
                 .Run(args, new Configuration(args));

file sealed class Configuration : ManualConfig
{
    public Configuration(string[] args)
    {
        AddColumnProvider(DefaultColumnProviders.Instance);
        AddLogger(ConsoleLogger.Default);
        AddExporter(MarkdownExporter.GitHub, JsonExporter.FullCompressed);

        if (!Array.Exists(args, static arg => arg is "-j" || arg.StartsWith("--job", StringComparison.Ordinal)))
            AddJob(ShortEnoughForGitHub());

        AddDiagnoser(MemoryDiagnoser.Default);
        AddValidator(JitOptimizationsValidator.FailOnError);

        WithOrderer(new DefaultOrderer(SummaryOrderPolicy.FastestToSlowest));
        WithArtifactsPath(ResolveArtifactsPath());

        static string ResolveArtifactsPath()
        {
            Assembly assembly = typeof(Configuration).Assembly;
            return assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                           .Single(a => a.Key == "ArtifactsPath").Value!;
        }
    }

    private static Job ShortEnoughForGitHub()
    {
        return Job.Default.WithWarmupCount(5)
                          .WithIterationTime(TimeInterval.FromMilliseconds(150))
                          .WithMinIterationCount(15)
                          .WithMaxIterationCount(20)
                          .AsDefault();
    }
}
