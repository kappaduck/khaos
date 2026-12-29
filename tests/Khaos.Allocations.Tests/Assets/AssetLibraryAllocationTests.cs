// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Allocations.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetLibraryAllocationTests : IDisposable
{
    private readonly AssetLibrary _assets = new();
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();
    private readonly Renderer _renderer;

    public AssetLibraryAllocationTests()
    {
        _window.Open(null, _options);
        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);

        _assets.Ready(_renderer, TestAssets.Root, NullLogger.Instance);
        _ = _assets.Load(Asset.Image(TestAssets.Quadrants));
    }

    public void Dispose()
    {
        _assets.Unload();
        _renderer.Dispose();
        _window.Close();
        _session.Dispose();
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
