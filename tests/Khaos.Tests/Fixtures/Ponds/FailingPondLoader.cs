// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;

namespace KappaDuck.Khaos.Tests.Fixtures.Ponds;

internal sealed class FailingPondLoader : IAssetLoader<Pond>
{
    public Pond Load(Stream file) => throw new FormatException("The pond has no water.");
}
