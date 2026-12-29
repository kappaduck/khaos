// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Mutation;
using System.Text.Json;

namespace KappaDuck.Khaos.Tools.Tests.Mutation;

internal sealed class MutationSummaryTests : IDisposable
{
    private const string Report = "reports/mutation-report.json";

    private static readonly Uri _run = new("https://github.com/kappaduck/khaos/actions/runs/7");

    private readonly Workspace _workspace = Workspace.Empty();
    private readonly StringWriter _output = new() { NewLine = "\n" };

    public void Dispose()
    {
        _output.Dispose();
        _workspace.Dispose();
    }

    [Test]
    public async Task WriteShouldWriteTheScoreOfEachFileThenOfTheProject()
    {
        MutationSummary.Write(Workspace.DataPath("Mutation/mutation-report.json"), _output);

        await Verify(_output.ToString(), "md");
    }

    [Test]
    public async Task WriteShouldLeaveOutAFileWithoutAMutantToTest()
    {
        MutationSummary.Write(Workspace.DataPath("Mutation/mutation-report.json"), _output);

        await _output.ToString().Should().NotContain("Descriptors.cs");
    }

    [Test]
    public async Task WriteShouldCountATimeoutAsDetected()
    {
        string report = _workspace.Write(Report, ReportOf("Timeout", "Survived"));

        MutationSummary.Write(report, _output);

        await _output.ToString().Should().Contain("Score: 50.00%, 1 of 2 mutants detected.");
    }

    [Test]
    public async Task WriteShouldLeaveTheErrorsOutOfTheScore()
    {
        string report = _workspace.Write(Report, ReportOf("Killed", "CompileError", "RuntimeError"));

        MutationSummary.Write(report, _output);

        await _output.ToString().Should().Contain("Score: 100.00%, 1 of 1 mutants detected.");
    }

    [Test]
    public async Task WriteShouldSayNoMutantWasTestedWhenEveryOneWasIgnored()
    {
        string report = _workspace.Write(Report, ReportOf("Ignored", "Ignored"));

        MutationSummary.Write(report, _output);

        await _output.ToString().Should().BeEqualTo("### Khaos.Analyzers\n\nNo mutant was tested: none of its code changed.\n");
    }

    [Test]
    public async Task WriteShouldFailOnAFileThatIsNotAReport()
    {
        string report = _workspace.Write(Report, "{}");

        await Assert.That(() => MutationSummary.Write(report, _output))
                    .ThrowsExactly<JsonException>();
    }

    [Test]
    public async Task WriteCommentShouldPutTheSummaryOfEachReportAfterTheLinkToTheRun()
    {
        string other = _workspace.Write(Report, ReportOf("Killed", "Survived"));

        MutationSummary.WriteComment([Workspace.DataPath("Mutation/mutation-report.json"), other], _run, _output);

        await Verify(_output.ToString(), "md");
    }

    [Test]
    public async Task WriteCommentShouldSayWhenNoRunLeftAReport()
    {
        MutationSummary.WriteComment([], _run, _output);

        await _output.ToString().Should().EndWith("No report: every run of Stryker.NET stopped before the end.\n");
    }

    private static string ReportOf(params ReadOnlySpan<string> statuses)
    {
        string mutants = string.Join(", ", statuses.ToArray().Select(static status => $$"""
            { "mutatorName": "Statement mutation", "replacement": ";", "location": { "start": { "line": 1, "column": 1 }, "end": { "line": 1, "column": 2 } }, "status": "{{status}}" }
            """));

        return $$"""
            { "projectRoot": "/work/duck/analyzers/Khaos.Analyzers", "files": { "/work/duck/analyzers/Khaos.Analyzers/Rule.cs": { "mutants": [{{mutants}}] } } }
            """;
    }
}
