// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Markdown;
using System.Globalization;

namespace KappaDuck.Khaos.Tools.Benchmarks;

internal sealed class ResultsTable
{
    private const string Allocated = "Allocated";
    private const string CodeFence = "```";
    private const string Mean = "Mean";
    private const string Method = "Method";
    private const string Nothing = "-";
    private const string Runtime = "Runtime";

    private static readonly string[] _known =
    [
        Method, Runtime, Mean, Allocated, "Job", "Toolchain", "Error", "StdDev", "Median", "Ratio", "RatioSD", "Alloc Ratio", "Gen0", "Gen1", "Gen2"
    ];

    private readonly int[] _parameters;
    private readonly MarkdownTable _table;

    private ResultsTable(string machine, MarkdownTable table)
    {
        Machine = machine;

        _parameters = [.. table.Header.ToArray().Index().Where(static column => !_known.Contains(column.Item, StringComparer.Ordinal)).Select(static column => column.Index)];
        _table = table;
    }

    internal string Machine { get; }

    internal static ResultsTable Parse(string report)
    {
        string[] lines = report.ReplaceLineEndings("\n").Split('\n');
        string[] table = [.. lines.Where(static line => line.StartsWith('|', StringComparison.Ordinal))];

        return new ResultsTable(MachineOf(lines), MarkdownTable.Parse(table));
    }

    internal string ToMarkdown()
    {
        int[] rows = RowsInOrder();
        string[] runtimes = [.. rows.Select(RuntimeOf).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

        List<string> lines =
        [
            Line([Method, .. _parameters.Select(column => _table.Header[column]), .. runtimes, Allocated]),
            Line([":---", .. Enumerable.Repeat("---:", _parameters.Length + runtimes.Length + 1)])
        ];

        foreach (IGrouping<string, int> call in rows.GroupBy(CallOf, StringComparer.Ordinal))
        {
            int first = call.First();
            IEnumerable<string> times = runtimes.Select(runtime => call.Where(row => RuntimeOf(row) == runtime).Select(row => Cell(row, Mean)).FirstOrDefault(Nothing));
            IEnumerable<string> allocations = call.Select(row => Cell(row, Allocated)).Distinct(StringComparer.Ordinal);

            lines.Add(Line([$"`{Cell(first, Method)}`", .. ParametersOf(first), .. times, string.Join(" / ", allocations)]));
        }

        return string.Join('\n', lines) + "\n";
    }

    private static string MachineOf(string[] lines)
    {
        int start = Array.IndexOf(lines, CodeFence);
        int end = start < 0 ? -1 : Array.IndexOf(lines, CodeFence, start + 1);

        return end < 0 ? string.Empty : string.Join('\n', lines[(start + 1)..end]).Trim();
    }

    private static string Line(IEnumerable<string> cells) => $"| {string.Join(" | ", cells)} |";

    // The report goes from the fastest to the slowest, which mixes the sizes of a same call.
    private int[] RowsInOrder()
    {
        int[] rows = [.. Enumerable.Range(0, _table.RowCount).Where(row => Cell(row, Method).Length > 0)];
        string[] methods = [.. rows.Select(row => Cell(row, Method)).Distinct(StringComparer.Ordinal)];
        StringComparer sizes = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);

        return [.. rows.OrderBy(row => Array.IndexOf(methods, Cell(row, Method))).ThenBy(CallOf, sizes)];
    }

    private string CallOf(int row) => string.Join('|', ParametersOf(row).Prepend(Cell(row, Method)));

    private IEnumerable<string> ParametersOf(int row) => _parameters.Select(column => Value(row, column));

    private string RuntimeOf(int row) => _table.ColumnIndexOf(Runtime) < 0 ? Mean : Cell(row, Runtime);

    private string Cell(int row, string column) => _table.ColumnIndexOf(column) is int index and >= 0 ? Value(row, index) : Nothing;

    // The first line of a group is in bold.
    private string Value(int row, int column) => _table[row, column].Trim('*');
}
