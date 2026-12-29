// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Numerics;
using TUnit.Mocks.Logging;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

[NotInParallel(Sequential.Engine)]
internal sealed class RendererTests : IDisposable
{
    private readonly SizeI _gameSize = new(320, 180);
    private readonly MockLogger<Renderer> _logger = Mock.Logger<Renderer>();
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _spare = new();
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public RendererTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, _logger, NullLogger.Instance);
        _canvas = new Canvas(_renderer);
    }

    public void Dispose()
    {
        VideoDriverSetup.RestoreRenderDriver();

        _renderer.Dispose();
        _spare.Close();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task PresentShouldShowTheFrame()
    {
        _canvas.Clear(Color.MidnightBlue);
        _renderer.Present();

        await Assert.That(_renderer.Present)
                    .ThrowsNothing();
    }

    [Test]
    public async Task CreateShouldTurnVSyncOff()
    {
        _spare.Open(null, _options);
        using Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Auto, _logger, NullLogger.Instance);

        int vsync = SDLRender.ReadVSync(renderer);

        await vsync.Should().BeZero();
    }

    [Test]
    public async Task CreateShouldTurnVSyncOn()
    {
        _spare.Open(null, _options);
        using Renderer renderer = Renderer.Create(_spare, VSync.Enabled, RenderDriver.Auto, _logger, NullLogger.Instance);

        int vsync = SDLRender.ReadVSync(renderer);

        await vsync.Should().BeEqualTo(1);
    }

    [Test]
    public void CreateShouldNotLogWhenTheDriverAcceptsVSync()
    {
        _spare.Open(null, _options);
        using Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Auto, _logger, NullLogger.Instance);

        _logger.VerifyNoLogs();
    }

    [Test]
    [OffscreenOnly]
    public async Task CreateShouldWaitForEveryRefreshWhenAdaptiveIsRefused()
    {
        _spare.Open(null, _options);
        using Renderer renderer = Renderer.Create(_spare, VSync.Adaptive, RenderDriver.Auto, _logger, NullLogger.Instance);

        int vsync = SDLRender.ReadVSync(renderer);

        await vsync.Should().BeEqualTo(1);
    }

    [Test]
    [OffscreenOnly]
    public async Task CreateShouldWaitForEveryRefreshWhenSeveralRefreshesAreRefused()
    {
        _spare.Open(null, _options);
        using Renderer renderer = Renderer.Create(_spare, VSync.Every(3), RenderDriver.Auto, _logger, NullLogger.Instance);

        int vsync = SDLRender.ReadVSync(renderer);

        await vsync.Should().BeEqualTo(1);
    }

    [Test]
    [OffscreenOnly]
    public void CreateShouldLogTheRefusedVSyncAsInformation()
    {
        _spare.Open(null, _options);
        using Renderer renderer = Renderer.Create(_spare, VSync.Adaptive, RenderDriver.Auto, _logger, NullLogger.Instance);

        _logger.VerifyLog()
            .AtLevel(LogLevel.Information)
            .ContainingMessage("Adaptive")
            .ContainingMessage("every refresh");
    }

    [Test]
    public async Task DisposeShouldDoNothingTheSecondTime()
    {
        _spare.Open(null, _options);
        Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Auto, _logger, NullLogger.Instance);

        renderer.Dispose();

        await Assert.That(renderer.Dispose)
                    .ThrowsNothing();
    }

    [Test]
    public async Task CreateShouldRejectAClosedWindow()
    {
        _window.Close();

        await Assert.That(() => Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, _logger, NullLogger.Instance))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task CreateShouldUseTheRenderDriver()
    {
        SDLEnvironment.Unset(NativeNames.RenderDriver);

        _spare.Open(null, _options);
        using Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Software, _logger, NullLogger.Instance);

        await SDLRender.NameOf(_spare).Should().BeEqualTo(NativeNames.SoftwareRenderer);
    }

    [Test]
    [OffscreenOnly]
    public async Task CreateShouldFallBackWhenTheRenderDriverIsMissing()
    {
        SDLEnvironment.Unset(NativeNames.RenderDriver);

        _spare.Open(null, _options);
        using Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Direct3D11, _logger, NullLogger.Instance);

        await SDLRender.NameOf(_spare).Should().NotBeEqualTo(NativeNames.Direct3D11Renderer);
    }

    [Test]
    [OffscreenOnly]
    public void CreateShouldWarnWhenTheRenderDriverIsMissing()
    {
        SDLEnvironment.Unset(NativeNames.RenderDriver);

        MockLogger<KhaosEngine> drivers = Mock.Logger<KhaosEngine>();
        _spare.Open(null, _options);

        using Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Direct3D11, _logger, drivers);

        drivers.VerifyLog().AtLevel(LogLevel.Warning).ContainingMessage(NativeNames.Direct3D11Renderer);
        _logger.VerifyNoLogs();
    }

    [Test]
    public async Task CreateShouldLetAnEnvironmentVariableWinOverTheRenderDriver()
    {
        SDLEnvironment.Set(NativeNames.RenderDriver, NativeNames.SoftwareRenderer);
        _spare.Open(null, _options);

        using Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Direct3D11, _logger, NullLogger.Instance);

        await SDLRender.NameOf(_spare).Should().BeEqualTo(NativeNames.SoftwareRenderer);
    }

    [Test]
    public async Task CreateShouldDrawOneUnitPerPixel()
    {
        Vector2 scale = SDLRender.ReadScale(_renderer);

        await scale.Should().BeEqualTo(Vector2.One);
    }

    [Test]
    public async Task ToDrawUnitsShouldDivideAMousePositionByTheScale()
    {
        _renderer.UpdateScale(2f);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 200f, 100f));

        _renderer.ToDrawUnits(ref native);

        await new Point(native.Motion.X, native.Motion.Y).Should().BeEqualTo(new Point(100f, 50f));
    }

    [Test]
    public async Task ToDrawUnitsShouldKeepAMousePositionAtAScaleOfOne()
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 200f, 100f));

        _renderer.ToDrawUnits(ref native);

        await new Point(native.Motion.X, native.Motion.Y).Should().BeEqualTo(new Point(200f, 100f));
    }

    [Test]
    public async Task ToDrawUnitsShouldLeaveAnEventWithoutAPositionAsItIs()
    {
        _renderer.UpdateScale(2f);
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 200, 100));

        _renderer.ToDrawUnits(ref native);

        await new SizeI(native.Window.Data1, native.Window.Data2).Should().BeEqualTo(new SizeI(200, 100));
    }

    [Test]
    public async Task ToDrawUnitsShouldThrowOnceTheRendererIsDisposed()
    {
        _spare.Open(null, _options);
        Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Auto, _logger, NullLogger.Instance);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_spare), 200f, 100f));

        renderer.Dispose();

        await Assert.That(() => renderer.ToDrawUnits(ref native))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game has exited, so it cannot draw anymore.");
    }

    [Test]
    public async Task PixelsPerUnitShouldBeOneAtFirst()
    {
        float pixels = _renderer.PixelsPerUnit;

        await pixels.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task CreateShouldMixTranslucentColorsWithWhatIsBehind()
    {
        SDL_BlendMode mode = SDLRender.ReadDrawBlendMode(_renderer);

        await mode.Should().BeEqualTo(SDL_BlendMode.Blend);
    }

    [Test]
    public async Task PixelArtShouldBeFalseByDefault()
    {
        bool pixelArt = _renderer.PixelArt;

        await pixelArt.Should().BeFalse();
    }

    [Test]
    public async Task UsePixelArtShouldKeepTheValue()
    {
        _renderer.UsePixelArt(true);

        await _renderer.PixelArt.Should().BeTrue();
    }

    [Test]
    public async Task UsePixelArtShouldChangeTheNativeDefault()
    {
        _renderer.UsePixelArt(true);

        await SDLRender.ReadDefaultScaleMode(_renderer).Should().BeEqualTo(SDL_ScaleMode.PixelArt);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldDrawOneUnitOverSeveralPixels()
    {
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        _canvas.Clear(Color.Teal);

        _canvas.Fill(new Rect(0f, 0f, 1f, 1f), Color.Crimson);

        await SDLRender.ReadPixel(_renderer, 1, 1).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 2, 2).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldGiveThePixelsOfOneUnitToTheShapes()
    {
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);

        await _renderer.PixelsPerUnit.Should().BeEqualTo(2f);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldKeepTheProportionsOfTheGameWithLetterbox()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        _canvas.Clear(Color.Teal);

        _canvas.Fill(new Rect(0f, 0f, 320f, 180f), Color.Crimson);

        await SDLRender.ReadPixel(_renderer, 0, 59).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 0, 60).Should().BeEqualTo(Color.Crimson);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldCutWhatGoesPastTheEdgeOfTheGame()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        _canvas.Clear(Color.Teal);

        _canvas.Fill(new Rect(0f, -20f, 320f, 20f), Color.Crimson);

        await SDLRender.ReadPixel(_renderer, 0, 59).Should().BeEqualTo(Color.Black);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldGrowByWholeMultiplesWithIntegerScale()
    {
        _window.Size = new SizeI(700, 400);
        _renderer.UseGameSize(_gameSize, Scaling.IntegerScale, Color.Black);
        _canvas.Clear(Color.Teal);

        _canvas.Fill(new Rect(0f, 0f, 320f, 180f), Color.Crimson);

        await SDLRender.ReadPixel(_renderer, 29, 19).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 30, 20).Should().BeEqualTo(Color.Crimson);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldCutWhatDoesNotFitWithOverscan()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Overscan, Color.Black);
        _canvas.Clear(Color.Teal);

        _canvas.Fill(new Rect(0f, 0f, 39f, 180f), Color.Crimson);

        await SDLRender.ReadPixel(_renderer, 0, 240).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldFillTheWindowWithOverscan()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Overscan, Color.Black);
        _canvas.Clear(Color.Teal);

        _canvas.Fill(new Rect(0f, 0f, 320f, 180f), Color.Crimson);

        await SDLRender.ReadPixel(_renderer, 0, 0).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 639, 479).Should().BeEqualTo(Color.Crimson);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldLoseTheProportionsOfTheGameWithStretch()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Stretch, Color.Black);
        _canvas.Clear(Color.Teal);

        _canvas.Fill(new Rect(0f, 0f, 30f, 30f), Color.Crimson);

        await SDLRender.ReadPixel(_renderer, 59, 79).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 60, 79).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    [OffscreenOnly]
    public async Task UseGameSizeShouldDrawInTheUnitsOfTheWindowWhenTheScalingIsDisabled()
    {
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        _renderer.UseGameSize(_gameSize, Scaling.Disabled, Color.Black);
        _canvas.Clear(Color.Teal);

        _canvas.Fill(new Rect(0f, 0f, 1f, 1f), Color.Crimson);

        await SDLRender.ReadPixel(_renderer, 0, 0).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 1, 1).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task UseGameSizeShouldThrowForAValueThatIsNotAScaling()
    {
        await Assert.That(() => _renderer.UseGameSize(_gameSize, (Scaling)12, Color.Black))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task UseGameSizeShouldThrowOnceTheRendererIsDisposed()
    {
        _spare.Open(null, _options);
        Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Auto, _logger, NullLogger.Instance);

        renderer.Dispose();

        await Assert.That(() => renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game has exited, so it cannot draw anymore.");
    }

    [Test]
    public async Task FollowTheWindowShouldFollowThePixelDensityWhenTheScalingIsDisabled()
    {
        _renderer.UpdateScale(2f);

        await SDLRender.ReadScale(_renderer).Should().BeEqualTo(new Vector2(2f, 2f));
    }

    [Test]
    public async Task FollowTheWindowShouldKeepAPixelDensityThatIsNotAWholeNumber()
    {
        _renderer.UpdateScale(1.25f);

        await SDLRender.ReadScale(_renderer).Should().BeEqualTo(new Vector2(1.25f, 1.25f));
    }

    [Test]
    public async Task FollowTheWindowShouldGiveThePixelsOfOneUnitToTheShapes()
    {
        _renderer.UpdateScale(1.5f);

        await _renderer.PixelsPerUnit.Should().BeEqualTo(1.5f);
    }

    [Test]
    public async Task FollowTheWindowShouldThrowOnceTheRendererIsDisposed()
    {
        _spare.Open(null, _options);
        Renderer renderer = Renderer.Create(_spare, VSync.Disabled, RenderDriver.Auto, _logger, NullLogger.Instance);

        renderer.Dispose();

        await Assert.That(() => renderer.UpdateScale(2f))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game has exited, so it cannot draw anymore.");
    }

    [Test]
    public async Task FollowTheWindowShouldLeaveThePixelDensityToTheScaling()
    {
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);

        _renderer.UpdateScale(2f);

        await SDLRender.ReadScale(_renderer).Should().BeEqualTo(Vector2.One);
    }

    [Test]
    [OffscreenOnly]
    public async Task FollowTheWindowShouldMeasureTheGameAgainOnceTheWindowIsResized()
    {
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        _window.Size = new SizeI(1280, 720);

        _renderer.UpdateScale(1f);

        await _renderer.PixelsPerUnit.Should().BeEqualTo(4f);
    }

    [Test]
    [OffscreenOnly]
    public async Task ToDrawUnitsShouldGiveAMousePositionInTheSizeOfTheGame()
    {
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 320f, 180f));

        _renderer.ToDrawUnits(ref native);

        await new Point(native.Motion.X, native.Motion.Y).Should().BeEqualTo(new Point(160f, 90f));
    }

    [Test]
    [OffscreenOnly]
    public async Task ToDrawUnitsShouldCountAMousePositionFromTheCornerOfTheGame()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 0f, 60f));

        _renderer.ToDrawUnits(ref native);

        await new Point(native.Motion.X, native.Motion.Y).Should().BeEqualTo(new Point(0f, 0f));
    }

    [Test]
    [OffscreenOnly]
    public async Task ToDrawUnitsShouldGiveANegativePositionOverABar()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 0f, 0f));

        _renderer.ToDrawUnits(ref native);

        await new Point(native.Motion.X, native.Motion.Y).Should().BeEqualTo(new Point(0f, -30f));
    }
}
