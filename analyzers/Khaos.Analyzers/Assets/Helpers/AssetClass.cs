// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed record AssetClass(string Name, string? Namespace, string Folder, EquatableArray<AssetPlaceholder> Placeholders);
