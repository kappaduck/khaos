// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetLibraryPlaceholderTests : IDisposable
{
    private readonly AssetLibrary _assets = new();
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Renderer _renderer;

    public AssetLibraryPlaceholderTests()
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
    public async Task LoadShouldGiveAPlaceholderItsSize()
    {
        Texture boss = _assets.Load(Asset.PlaceholderImage(TestAssets.Missing, 20, 12));

        await boss.Size.Should().BeEqualTo(new SizeI(20, 12));
    }

    [Test]
    [Arguments(0, 0)]
    [Arguments(8, 8)]
    public async Task LoadShouldGiveAPlaceholderItsMagentaSquares(int x, int y)
    {
        Canvas canvas = new(_renderer);

        canvas.Draw(_assets.Load(Asset.PlaceholderImage(TestAssets.Missing, 20, 12)));
        Color pixel = SDLRender.ReadPixel(_renderer, x, y);

        await pixel.Should().BeEqualTo(Color.Magenta);
    }

    [Test]
    [Arguments(8, 0)]
    [Arguments(0, 8)]
    public async Task LoadShouldGiveAPlaceholderItsBlackSquares(int x, int y)
    {
        Canvas canvas = new(_renderer);

        canvas.Draw(_assets.Load(Asset.PlaceholderImage(TestAssets.Missing, 20, 12)));
        Color pixel = SDLRender.ReadPixel(_renderer, x, y);

        await pixel.Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task LoadShouldGiveTheImageOfAPlaceholderOnceItsFileIsThere()
    {
        Texture texture = _assets.Load(Asset.PlaceholderImage(TestAssets.Quadrants, 64, 64));

        await texture.Size.Should().BeEqualTo(new SizeI(TestAssets.QuadrantsSize, TestAssets.QuadrantsSize));
    }

    [Test]
    public async Task LoadShouldThrowForAPlaceholderWhoseFileIsNotAnImage()
    {
        await Assert.That(() => _assets.Load(Asset.PlaceholderImage(TestAssets.Broken, 64, 64)))
                    .ThrowsExactly<AssetLoadException>();
    }

    [Test]
    public async Task LoadShouldWarnThatItShowsAPlaceholder()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);
        _assets.Ready(_renderer, TestAssets.Root, loggers.CreateLogger<AssetLibrary>());

        _ = _assets.Load(Asset.PlaceholderImage(TestAssets.Missing, 20, 12));

        string messages = string.Join(Environment.NewLine, logs.Entries.Select(static log => log.Message));
        await messages.Should().BeEqualTo("The image assets/missing.png is not there yet, so the game shows a placeholder of 20 × 12.");
    }

    [Test]
    public async Task ReloadShouldMakeThePlaceholderAgain()
    {
        Texture boss = _assets.Load(Asset.PlaceholderImage(TestAssets.Missing, 20, 12));
        nint before = unsafe ((nint)boss.Handle);

        _assets.Reload();
        nint after = unsafe ((nint)boss.Handle);

        await after.Should().NotBeEqualTo(before);
    }
}
