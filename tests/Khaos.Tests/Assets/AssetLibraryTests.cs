// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetLibraryTests : IDisposable
{
    private readonly AssetLibrary _assets = new();
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Renderer _renderer;

    public AssetLibraryTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        _assets.Ready(_renderer, TestAssets.Root, NullLogger.Instance);
    }

    public void Dispose()
    {
        _assets.Unload();
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task LoadShouldThrowBeforeTheAssetsAreReady()
    {
        AssetLibrary assets = new();

        await Assert.That(() => assets.Load(Asset.Image(TestAssets.Quadrants)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The assets are not ready yet. Load them from Initialize or later.");
    }

    [Test]
    public async Task LoadShouldThrowForAnAssetWithoutAFile()
    {
        await Assert.That(() => _assets.Load(default(Asset<Texture>)))
                    .ThrowsExactly<ArgumentException>()
                    .WithParameterName("asset");
    }

    [Test]
    public async Task LoadShouldLoadTheImageAtThePath()
    {
        Texture texture = _assets.Load(Asset.Image(TestAssets.Quadrants));

        await texture.Size.Should().BeEqualTo(new SizeI(TestAssets.QuadrantsSize, TestAssets.QuadrantsSize));
    }

    [Test]
    public async Task LoadShouldReturnTheSameTextureForTheSamePath()
    {
        Texture first = _assets.Load(Asset.Image(TestAssets.Quadrants));

        Texture second = _assets.Load(Asset.Image(TestAssets.Quadrants));

        await second.Should().BeSameReferenceAs(first);
    }

    [Test]
    public async Task UnloadShouldFreeTheTexturesItLoaded()
    {
        Texture texture = _assets.Load(Asset.Image(TestAssets.Quadrants));

        _assets.Unload();

        await Assert.That(() => unsafe (texture.Handle is not null))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task UnloadShouldDoNothingTheSecondTime()
    {
        _assets.Unload();

        await Assert.That(_assets.Unload)
                    .ThrowsNothing();
    }

    [Test]
    public async Task LoadShouldThrowOnceTheAssetsAreReleased()
    {
        _assets.Unload();

        await Assert.That(() => _assets.Load(Asset.Image(TestAssets.Quadrants)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The assets are gone: the game has exited.");
    }

    [Test]
    public async Task ReloadShouldLoadEveryTextureAgain()
    {
        Texture texture = _assets.Load(Asset.Image(TestAssets.Quadrants));
        nint before = unsafe ((nint)texture.Handle);

        _assets.Reload();
        nint after = unsafe ((nint)texture.Handle);

        await after.Should().NotBeEqualTo(before);
    }

    [Test]
    public async Task ReloadShouldDoNothingOnceTheAssetsAreReleased()
    {
        _assets.Unload();

        await Assert.That(_assets.Reload)
                    .ThrowsNothing();
    }

    [Test]
    public async Task LoadShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _assets.Load(Asset.Image(TestAssets.Quadrants))))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }
}
