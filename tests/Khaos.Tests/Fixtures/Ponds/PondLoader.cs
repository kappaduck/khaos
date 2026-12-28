// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;

namespace KappaDuck.Khaos.Tests.Fixtures.Ponds;

internal sealed class PondLoader : IAssetLoader<Pond>
{
    public Pond Load(Stream file)
    {
        using StreamReader reader = new(file);
        return new Pond(reader.ReadToEnd());
    }
}
