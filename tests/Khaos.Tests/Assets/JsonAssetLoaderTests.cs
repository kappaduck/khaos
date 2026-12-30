// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tests.Fixtures.Ponds;
using System.Text.Json;

namespace KappaDuck.Khaos.Tests.Assets;

internal sealed class JsonAssetLoaderTests
{
    private readonly PondLevelLoader _loader = new();

    [Test]
    public async Task LoadShouldRefuseAFileThatHoldsNull()
    {
        await using MemoryStream file = new("null"u8.ToArray());

        await Assert.That(() => _loader.Load(file))
                    .ThrowsExactly<JsonException>()
                    .WithMessage("The file holds null.");
    }
}
