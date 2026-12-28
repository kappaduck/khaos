// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Assets;

internal static class SharedAssetLoader<TLoader> where TLoader : new()
{
    internal static TLoader Instance { get; } = new();
}
