// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Tests.Helpers;

internal sealed class ListedFiles(params string[] paths) : AdditionalText
{
    private readonly SourceText _text = SourceText.From(string.Join('\n', paths));

    internal static readonly ImmutableDictionary<string, string> Options = ImmutableDictionary<string, string>.Empty.Add("build_metadata.AdditionalFiles.KhaosAssetList", "true");

    internal bool WasRead { get; private set; }

    public override string Path => "khaos.assets.txt";

    public override SourceText GetText(CancellationToken cancellationToken = default)
    {
        WasRead = true;
        return _text;
    }
}
