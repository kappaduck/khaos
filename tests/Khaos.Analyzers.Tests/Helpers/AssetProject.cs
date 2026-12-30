// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Helpers;

internal static class AssetProject
{
    internal static string[] SourcesOf(ListedFiles files, params ReadOnlySpan<string> sources)
    {
        string[] written = [AssetSources.Framework, .. sources];
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(files, written);

        return [.. written, .. generated.GeneratedFiles.Values];
    }
}
