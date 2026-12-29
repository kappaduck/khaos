// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Tests.Helpers.Assertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel]
internal sealed class AssetLibraryMemoryTests : IDisposable
{
    private readonly TestGraphics _graphics = new();

    private readonly Renderer _renderer;

    public AssetLibraryMemoryTests()
    {
        _renderer = _graphics.Renderer;
        LoadAndRelease();
    }

    public void Dispose() => _graphics.Dispose();

    [Test]
    public async Task LoadShouldKeepNativeMemoryForTheTexture()
    {
        AssetLibrary assets = new();
        assets.Ready(_renderer, TestAssets.Root, NullLogger.Instance);
        SDLAllocationScope allocations = SDLAllocations.Track();

        using (allocations)
            _ = assets.Load(Asset.Image(TestAssets.Quadrants));

        assets.Unload();
        await allocations.Should().NotBeFreed();
    }

    [Test]
    public async Task UnloadShouldFreeTheMemoryOfTheTexturesItLoaded()
    {
        using SDLAllocationScope allocations = SDLAllocations.Track();

        LoadAndRelease();

        await allocations.Should().BeFreed();
    }

    private void LoadAndRelease()
    {
        AssetLibrary assets = new();
        assets.Ready(_renderer, TestAssets.Root, NullLogger.Instance);

        _ = assets.Load(Asset.Image(TestAssets.Quadrants));
        assets.Unload();
    }
}
