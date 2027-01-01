// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Text;
using System.Text.RegularExpressions;

namespace KappaDuck.Khaos.Tools.Benchmarks;

public static partial class ResultsPage
{
    private const string FrameSuffix = "Frame";
    private const string NameSuffix = "Benchmarks";
    private const string ResultsFolder = "artifacts/benchmarks";
    private const string ReportSuffix = "-report-github.md";

    public const string PagePath = "docs/performance/index.md";

    public static async Task<bool> UpdateAsync(string root)
    {
        string folder = Path.Combine(root, ResultsFolder);
        string pagePath = Path.Combine(root, PagePath);
        string comparisonPath = Path.Combine(folder, "comparison.md");

        IReadOnlyList<Report> frames = await ReadReportsAsync(folder, $"*.Frames.*{ReportSuffix}");
        IReadOnlyList<Report> micro = await ReadReportsAsync(folder, $"*.Micro.*{ReportSuffix}");
        string? comparison = File.Exists(comparisonPath) ? await File.ReadAllTextAsync(comparisonPath) : null;

        string? page = AddResults(await File.ReadAllTextAsync(pagePath), comparison, frames, micro);

        if (page is null)
            return false;

        await File.WriteAllTextAsync(pagePath, page);
        return true;
    }

    private static async Task<IReadOnlyList<Report>> ReadReportsAsync(string folder, string pattern)
    {
        if (!Directory.Exists(folder))
            return [];

        string[] files = Directory.GetFiles(folder, pattern);
        Array.Sort(files, StringComparer.Ordinal);

        List<Report> reports = [];

        foreach (string file in files)
            reports.Add(new Report(TitleOf(Path.GetFileName(file)), ResultsTable.Parse(await File.ReadAllTextAsync(file))));

        return reports;
    }

    private static string TitleOf(string fileName)
    {
        string name = fileName[..^ReportSuffix.Length];
        name = name[(name.LastIndexOf('.', StringComparison.Ordinal) + 1)..];
        name = TrimEnd(TrimEnd(name, NameSuffix), FrameSuffix);

        return name.Length == 0 ? "An empty game" : WordStart.Replace(name, static match => $" {match.Value.ToLowerInvariant()}");

        static string TrimEnd(string text, string suffix) => text.EndsWith(suffix, StringComparison.Ordinal) ? text[..^suffix.Length] : text;
    }

    private static string? AddResults(string page, string? comparison, IReadOnlyList<Report> frames, IReadOnlyList<Report> micro)
    {
        if (frames.Count + micro.Count == 0)
            return null;

        StringBuilder builder = new(BeforeNote(page));

        if (comparison is not null)
            builder.Append(comparison).Append('\n');

        AddFrames(builder, frames);
        AddCalls(builder, micro);
        AddMachine(builder, frames.Concat(micro).First().Table.Machine);

        return builder.ToString().TrimEnd() + "\n";
    }

    private static string BeforeNote(string page)
    {
        int note = page.IndexOf("> [!NOTE]", StringComparison.Ordinal);
        return note < 0 ? page : page[..note];
    }

    private static void AddFrames(StringBuilder builder, IReadOnlyList<Report> reports)
    {
        if (reports.Count == 0)
            return;

        builder.Append("## One whole picture\n");

        foreach (Report report in reports)
            builder.Append("\n### ").Append(report.Title).Append("\n\n").Append(report.Table.ToMarkdown());

        builder.Append('\n');
    }

    private static void AddCalls(StringBuilder builder, IReadOnlyList<Report> reports)
    {
        if (reports.Count == 0)
            return;

        builder.Append("## One call at a time\n\nOpen the one that you need.\n\n");

        foreach (Report report in reports)
            AddDetails(builder, report.Title, report.Table.ToMarkdown());
    }

    private static void AddMachine(StringBuilder builder, string machine)
    {
        if (machine.Length > 0)
            AddDetails(builder, "The computer that measured", $"```text\n{machine}\n```\n");
    }

    private static void AddDetails(StringBuilder builder, string summary, string content)
        => builder.Append("<details>\n<summary>").Append(summary).Append("</summary>\n\n").Append(content).Append("\n</details>\n\n");

    [GeneratedRegex("(?<=[a-z0-9])[A-Z](?=[a-z])", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex WordStart { get; }

    private sealed record Report(string Title, ResultsTable Table);
}
