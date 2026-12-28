// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed record AssetConflict(string Path, string Name, string? Other);
