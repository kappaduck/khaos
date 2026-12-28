// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed record AssetFile(string Name, string Path, AssetKind Kind, AssetPlaceholder? Placeholder);
