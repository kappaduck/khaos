// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Benchmarks;
using KappaDuck.Khaos.Tools.Tests.Helpers;

namespace KappaDuck.Khaos.Tools.Tests.Benchmarks;

internal sealed class ResultsPageTests : IDisposable
{
    private const string Results = "artifacts/benchmarks";
    private const string Page = "# Performance\n\nHow Khaos is measured.\n\n> [!NOTE]\n> The tables appear here once a release is benchmarked.\n";
    private const string Frame =
        """
        ```

        BenchmarkDotNet v1.0, a made-up computer
        Memory: 16 GB

        ```
        | Method          | Job            | Runtime        | Events | Mean     | Error    | Ratio | Allocated |
        |---------------- |--------------- |--------------- |------- |---------:|---------:|------:|----------:|
        | **FrameWithEvents** | .NET 11.0      | .NET 11.0      | **8**      | 30.00 μs | 0.100 μs |  1.00 |         - |
        | FrameWithEvents | NativeAOT 11.0 | NativeAOT 11.0 | 8      | 31.00 μs | 0.100 μs |  1.03 |      72 B |
        |                 |                |                |        |          |          |       |           |
        | FrameWithEvents | .NET 11.0      | .NET 11.0      | 64     | 40.00 μs | 0.100 μs |  1.00 |         - |
        | FrameWithEvents | NativeAOT 11.0 | NativeAOT 11.0 | 64     | 41.00 μs | 0.100 μs |  1.02 |         - |
        """;

    private const string Color =
        """
        | Method | Mean | Allocated |
        |------- |-----:|----------:|
        | Lerp   | 1 ns |         - |
        """;

    private const string Comparison = "## Compared with 0.1.0\n\nNo change.\n";

    private readonly Workspace _workspace = Workspace.Empty();
    private readonly string _page;

    public ResultsPageTests() => _page = _workspace.Write(ResultsPage.PagePath, Page);

    public void Dispose() => _workspace.Dispose();

    [Test]
    public async Task UpdateAsyncShouldPutTheReportsUnderTheirHeadingsInPlaceOfTheNote()
    {
        _workspace.Write($"{Results}/KappaDuck.Khaos.Benchmarks.Frames.Events.EventFrameBenchmarks-report-github.md", Frame);
        _workspace.Write($"{Results}/KappaDuck.Khaos.Benchmarks.Micro.Graphics.ColorBenchmarks-report-github.md", Color);
        _workspace.Write($"{Results}/comparison.md", Comparison);

        await ResultsPage.UpdateAsync(_workspace.Root);

        await VerifyFile(_page);
    }

    [Test]
    public async Task UpdateAsyncShouldLeaveThePageAsItIsWithoutAReport()
    {
        _workspace.Write($"{Results}/comparison.md", Comparison);

        bool updated = await ResultsPage.UpdateAsync(_workspace.Root);

        await updated.Should().BeFalse();
        await VerifyFile(_page);
    }

    [Test]
    [Arguments("Frames.Loop.FrameBenchmarks", "### An empty game")]
    [Arguments("Frames.Shapes.KeptShapeFrameBenchmarks", "### Kept shape")]
    [Arguments("Micro.Mathematics.RectIBenchmarks", "<summary>RectI</summary>")]
    [Arguments("Micro.Mathematics.Vector2ExtensionsBenchmarks", "<summary>Vector2 extensions</summary>")]
    public async Task UpdateAsyncShouldGiveATitleToEachReport(string benchmarks, string title)
    {
        _workspace.Write($"{Results}/KappaDuck.Khaos.Benchmarks.{benchmarks}-report-github.md", Color);

        await ResultsPage.UpdateAsync(_workspace.Root);
        string page = await File.ReadAllTextAsync(_page);

        await page.Should().Contain(title);
    }

    [Test]
    public async Task UpdateAsyncShouldPutTheSmallestSizeFirst()
    {
        const string report = "| Method | Count | Mean | Allocated |\n|---|---|---|---|\n| Add | 1000 | 9 ns | - |\n| Add | 16 | 90 ns | - |\n";
        _workspace.Write($"{Results}/KappaDuck.Khaos.Benchmarks.Micro.ListBenchmarks-report-github.md", report);

        await ResultsPage.UpdateAsync(_workspace.Root);
        string page = await File.ReadAllTextAsync(_page);

        await page.Should().Contain("| `Add` | 16 | 90 ns | - |\n| `Add` | 1000 | 9 ns | - |\n");
    }
}
