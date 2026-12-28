// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed record AssetKind(string Extension, string TypeName, string Create, bool IsPublic)
{
    private const string ImageCreate = "Image";
    private const string TextCreate = "Text";

    internal bool IsImage => string.Equals(Create, ImageCreate, StringComparison.Ordinal);

    internal bool IsText => string.Equals(Create, TextCreate, StringComparison.Ordinal);

    internal static AssetKind Custom(string extension, string typeName, string loaderName, bool isPublic)
        => new(extension, typeName, $"Custom<{typeName}, {loaderName}>", isPublic);

    internal static AssetKind Image(string extension) => new(extension, "global::KappaDuck.Khaos.Graphics.Rendering.Texture", ImageCreate, true);

    internal static AssetKind Text(string extension) => new(extension, "string", TextCreate, true);
}
