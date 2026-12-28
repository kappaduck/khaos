// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;

namespace KappaDuck.Khaos.Tests.Fixtures.Ponds;

internal sealed class EmptyPondLoader : IAssetLoader<Pond>
{
    public Pond Load(Stream file) => null!;
}
