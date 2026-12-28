// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed class AssetKinds(IEnumerable<AssetKind> loaders)
{
    private static readonly AssetKind[] _known =
    [
        AssetKind.Image(".bmp"),
        AssetKind.Image(".jpeg"),
        AssetKind.Image(".jpg"),
        AssetKind.Image(".png"),
        AssetKind.Image(".qoi"),
        AssetKind.Image(".svg"),
        AssetKind.Image(".tga"),
        AssetKind.Image(".webp"),
        AssetKind.Text(".csv"),
        AssetKind.Text(".txt")
    ];

    private static readonly string[] _readByPath = [".ani", ".cur", ".gif", ".ico"];

    private readonly AssetKind[] _kinds = [.. loaders.Concat(_known).OrderByDescending(static kind => kind.Extension.Length)];

    internal AssetKind? Of(string path)
    {
        string file = path[(path.LastIndexOf('/') + 1)..];

        return Array.Find(_kinds, kind => file.Length > kind.Extension.Length && file.EndsWith(kind.Extension, StringComparison.OrdinalIgnoreCase));
    }

    internal bool IsUnread(string path)
        => Of(path) is null && Path.GetExtension(path).Length > 1 && !_readByPath.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    internal string? NameOf(string file)
    {
        int extension = Of(file)?.Extension.Length ?? Path.GetExtension(file).Length;

        return AssetPaths.NameOf(file[..^extension]);
    }
}
