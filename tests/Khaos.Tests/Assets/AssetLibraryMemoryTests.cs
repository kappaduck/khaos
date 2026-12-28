// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Tests.Helpers.Assertions;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel]
internal sealed class AssetLibraryMemoryTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Renderer _renderer;

    public AssetLibraryMemoryTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        LoadAndRelease();
    }

    public void Dispose()
    {
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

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
