#!/usr/bin/env dotnet

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:project ../Khaos.Tools/Khaos.Tools.csproj

using KappaDuck.Khaos.Tools.Actions;
using KappaDuck.Khaos.Tools.Mutation;

const string Report = "mutation-report.json";

return args switch
{
    ["summary", string output] => Summary(output),
    ["checks", string folder] => await ChecksAsync(folder),
    _ => Script.Usage(
        "dotnet tools/mutation/report.cs summary <output>   (the --output folder of a run of Stryker.NET)",
        "dotnet tools/mutation/report.cs checks <folder>    (the downloaded reports; reads GITHUB_TOKEN, HeadSha and the variables of the workflow)"),
};

static int Summary(string output)
{
    string report = Path.Combine(output, "reports", Report);

    if (!File.Exists(report))
    {
        GitHubActions.Error($"Stryker.NET wrote no report in '{output}': its log says why.");
        return Script.Failed;
    }

    using StringWriter summary = new() { NewLine = "\n" };
    MutationSummary.Write(report, summary);

    Console.Write(summary);
    GitHubActions.AppendStepSummary(summary.ToString());
    return 0;
}

static Task<int> ChecksAsync(string folder) => Script.RunAsync(async () =>
{
    string[] reports = [.. Directory.EnumerateFiles(folder, Report, SearchOption.AllDirectories).Order(StringComparer.Ordinal)];
    Uri run = new($"{Variable("GITHUB_SERVER_URL")}/{Variable("GITHUB_REPOSITORY")}/actions/runs/{Variable("GITHUB_RUN_ID")}");

    await using (StreamWriter comment = new(Path.Combine(folder, "comment.md")) { NewLine = "\n" })
        MutationSummary.WriteComment(reports, run, comment);

    using HttpClient http = GitHubApi.Create("khaos-mutation", Variable("GITHUB_TOKEN"));
    int published = await MutationChecks.PublishAsync(http, Variable("GITHUB_REPOSITORY"), Variable("HeadSha"), Variable("GITHUB_WORKSPACE"), reports);

    Console.WriteLine($"Published {published} {(published == 1 ? "mutant" : "mutants")} from {reports.Length} {(reports.Length == 1 ? "report" : "reports")} to '{MutationChecks.Name}'.");
    return 0;
});

static string Variable(string name)
    => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value ? value : throw new InvalidOperationException($"{name} is not set.");
