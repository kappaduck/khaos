// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Markdown;
using System.Globalization;

namespace KappaDuck.Khaos.Tools.Mutation;

public static class MutationSummary
{
    public static void Write(string reportPath, TextWriter output)
    {
        ArgumentException.ThrowIfNullOrEmpty(reportPath);
        ArgumentNullException.ThrowIfNull(output);

        MutationReport report = MutationReport.Load(reportPath);

        List<(string Path, MutantCounts Counts)> files =
        [
            .. report.Files
                .Select(file => (Path: report.PathInProject(file.Key), Counts: MutantCounts.Of(file.Value.Mutants)))
                .Where(static file => file.Counts.Valid > 0)
                .OrderBy(static file => file.Path, StringComparer.Ordinal),
        ];

        output.WriteLine($"### {report.Project}");
        output.WriteLine();

        if (files.Count == 0)
        {
            output.WriteLine("No mutant was tested: none of its code changed.");
            return;
        }

        MarkdownTable table = MarkdownTable.Parse(["| File | Score | Killed | Timeout | Survived | No coverage |", "| :-- | --: | --: | --: | --: | --: |"]);
        MutantCounts total = default;

        foreach ((string path, MutantCounts counts) in files)
        {
            table.Insert(table.RowCount, $"`{path}`", Percent(counts.Score), Count(counts.Killed), Count(counts.Timeout), Count(counts.Survived), Count(counts.NoCoverage));
            total += counts;
        }

        foreach (string line in table.Render())
            output.WriteLine(line);

        output.WriteLine();
        output.WriteLine($"Score: {Percent(total.Score)}, {Count(total.Detected)} of {Count(total.Valid)} mutants detected.");
    }

    public static void WriteComment(IEnumerable<string> reportPaths, Uri run, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(reportPaths);
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(output);

        output.WriteLine("## Mutation testing");
        output.WriteLine();
        output.WriteLine("Stryker.NET mutated the code this pull request changes. A surviving mutant shows on its line in *Files changed*,");
        output.WriteLine($"and the full reports are in the [artifacts of the run]({run}).");

        bool any = false;

        foreach (string report in reportPaths)
        {
            output.WriteLine();
            Write(report, output);
            any = true;
        }

        if (!any)
        {
            output.WriteLine();
            output.WriteLine("No report: every run of Stryker.NET stopped before the end.");
        }
    }

    private static string Count(int count) => count.ToString(CultureInfo.InvariantCulture);

    private static string Percent(double score) => score.ToString("0.00", CultureInfo.InvariantCulture) + "%";
}
