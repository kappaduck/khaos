// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Allocations.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetLibraryAllocationTests : IDisposable
{
    private readonly AssetLibrary _assets = new();
    private readonly TestGraphics _graphics = new();

    public AssetLibraryAllocationTests()
    {
        _assets.Ready(_graphics.Renderer, TestAssets.Root, NullLogger.Instance);
        _ = _assets.Load(Asset.Image(TestAssets.Quadrants));
    }

    public void Dispose()
    {
        _assets.Unload();
        _graphics.Dispose();
    }

    [Test]
    public async Task LoadShouldNotAllocateForAnImageAlreadyLoaded()
    {
        long allocated = Allocated.By(_assets, static assets => _ = assets.Load(Asset.Image(TestAssets.Quadrants)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task RefreshShouldNotAllocateWithoutAChange()
    {
        _assets.Follow(new ChangedAssetQueue(TimeProvider.System));

        long allocated = Allocated.By(_assets, static assets => assets.Refresh());

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task LoadShouldNotAllocateForATextAlreadyLoaded()
    {
        _ = _assets.Load(Asset.Text(TestAssets.Harbor));

        long allocated = Allocated.By(_assets, static assets => _ = assets.Load(Asset.Text(TestAssets.Harbor)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task LoadShouldNotAllocateForAnImageAlreadyLoadedWithABackslash()
    {
        long allocated = Allocated.By(_assets, static assets => _ = assets.Load(Asset.Image(@"assets\quadrants.png")));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task LoadShouldNotAllocateForAnImageAlreadyLoadedUnderAnotherSpelling()
    {
        long allocated = Allocated.By(_assets, static assets => _ = assets.Load(Asset.Image("./assets/quadrants.png")));

        await allocated.Should().BeZero();
    }
}
