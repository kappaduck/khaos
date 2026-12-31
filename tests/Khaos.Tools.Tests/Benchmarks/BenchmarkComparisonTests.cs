// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Benchmarks;
using KappaDuck.Khaos.Tools.Tests.Helpers;

namespace KappaDuck.Khaos.Tools.Tests.Benchmarks;

internal sealed class BenchmarkComparisonTests
{
    private static readonly ComparisonOptions _options = new(
    Workspace.DataPath("Benchmarks/base.json"),
    Workspace.DataPath("Benchmarks/diff.json"),
    "0.1.0",
    "0.2.0",
    "5%",
    Strict: true);

    [Test]
    public async Task WriteShouldWriteTheExpectedComparison()
    {
        await using StringWriter output = new() { NewLine = "\n" };

        BenchmarkComparison.Write(output, _options);

        await Verify(output.ToString(), "md");
    }

    [Test]
    public async Task WriteShouldCountTheBenchmarkThatAllocatesMore()
    {
        await using StringWriter output = new();

        int allocationsUp = BenchmarkComparison.Write(output, _options);

        await allocationsUp.Should().BeEqualTo(1);
    }

    [Test]
    [Arguments(9, "1 benchmark has too few measurements to tell a change in time.")]
    [Arguments(10, "| Slower |")]
    public async Task WriteShouldWarnAboutTooFewMeasurements(int measurements, string expected)
    {
        using Workspace workspace = Workspace.Empty();
        string before = workspace.Write("base.json", ReportOf(measurements, 1000));
        string after = workspace.Write("diff.json", ReportOf(measurements, 1200));
        await using StringWriter output = new();

        BenchmarkComparison.Write(output, _options with { Base = before, Diff = after });

        await output.ToString().Should().Contain(expected);
    }

    [Test]
    public async Task WriteShouldFindNoChangeBetweenARunAndItself()
    {
        await using StringWriter output = new() { NewLine = "\n" };

        int allocationsUp = BenchmarkComparison.Write(output, _options with { Diff = _options.Base });

        await allocationsUp.Should().BeZero();
        await output.ToString().Should().Contain("No change beyond 5% since 0.1.0.");
    }

    private static string ReportOf(int measurements, int nanoseconds) => $$"""
        {
          "Benchmarks": [
            {
              "DisplayInfo": "RectBenchmarks.Union: DefaultJob",
              "FullName": "KappaDuck.Khaos.Benchmarks.Micro.Mathematics.RectBenchmarks.Union",
              "Statistics": { "OriginalValues": [{{string.Join(", ", Enumerable.Range(nanoseconds, measurements))}}], "Median": {{nanoseconds}} }
            }
          ]
        }
        """;
}
