// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal static class AssetList
{
    internal const string Metadata = "build_metadata.AdditionalFiles.KhaosAssetList";

    internal static bool IsList(AdditionalText file, AnalyzerConfigOptionsProvider options)
        => options.GetOptions(file).TryGetValue(Metadata, out string? value) && string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    internal static EquatableArray<string> Read(IEnumerable<AdditionalText> lists, CancellationToken cancellationToken)
    {
        return lists
            .SelectMany(list => list.GetText(cancellationToken)?.Lines.Select(static line => line.ToString().Trim()) ?? [])
            .Where(static path => path.Length > 0)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(static path => path, StringComparer.Ordinal)
            .ToEquatableArray();
    }
}
