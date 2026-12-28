// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;

namespace KappaDuck.Khaos.Tests.Fixtures.Ponds;

internal sealed class FrozenPondLoader : IAssetLoader<FrozenPond>
{
    public FrozenPond Load(Stream file) => new();
}
