// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Hosting.Logging;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class KhaosEngineTests : IDisposable
{
    private const string Category = "KappaDuck.Khaos.Hosting";

    private readonly Mock<Game2D> _dig = Game2D.Mock("Dig", 320, 180);
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly WindowOptions _largeWindow = new() { Width = 640, Height = 360 };
    private readonly GraphicsOptions _unscaled = new() { VSync = VSync.Disabled, Scaling = Scaling.Disabled };

    public void Dispose()
    {
        GameMetadata.Clear();
        SDLEnvironment.Unset(NativeNames.MainCallbackRate);
        VideoDriverSetup.RestoreRenderDriver();
    }

    [Test]
    public async Task StartShouldUseTheRenderDriver()
    {
        SDLEnvironment.Unset(NativeNames.RenderDriver);
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, RenderDriver = RenderDriver.Software };

        using RunningLoop _ = TestEngine.Start(_game, graphics);

        await SDLRender.NameOf(_game.Object.Window).Should().BeEqualTo(NativeNames.SoftwareRenderer);
    }

    [Test]
    [OffscreenOnly]
    public async Task StartShouldWarnWhenTheRenderDriverIsMissing()
    {
        SDLEnvironment.Unset(NativeNames.RenderDriver);
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, RenderDriver = RenderDriver.Direct3D11 };
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);

        using RunningLoop _ = TestEngine.Start(_game, graphics, loggers);

        await logs.Entries.Count(static log => log.Category == Category && log.Level == LogLevel.Warning).Should().BeEqualTo(1);
    }

    [Test]
    [OffscreenOnly]
    public async Task StartShouldLogTheDriversByTheirNames()
    {
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, RenderDriver = RenderDriver.Software };
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Information);

        using RunningLoop _ = TestEngine.Start(_game, graphics, loggers);

        RecordedLog started = logs.Entries.Single(static log => log.Category == Category && log.Level == LogLevel.Information);
        await started.Message.Should().Contain("started on Offscreen with Software (native ");
    }

    [Test]
    public async Task StartShouldLogTheVersionsOnce()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Information);

        using RunningLoop _ = TestEngine.Start(_game, loggers);

        await logs.Entries.Count(static log => log.Category == Category).Should().BeEqualTo(1);
    }

    [Test]
    [OffscreenOnly]
    public async Task StartShouldAttachTheNativeLogBeforeTheNativeSession()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Debug);

        using RunningLoop _ = TestEngine.Start(_game, loggers);

        bool logged = logs.Entries.Any(static log => log.Category.StartsWith(NativeLog.Category, StringComparison.Ordinal) && log.Message.Contains(NativeNames.OffscreenVideoDriver, StringComparison.Ordinal));
        await logged.Should().BeTrue();
    }

    [Test]
    public async Task StartShouldLimitTheFrameRate()
    {
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, MaxFrameRate = 30 };

        using RunningLoop _ = TestEngine.Start(_game, graphics);

        await SDLHints.Get(NativeNames.MainCallbackRate).Should().BeEqualTo("30");
    }

    [Test]
    public async Task StartShouldThrowWhenAGameIsAlreadyRunning()
    {
        using RunningLoop _ = TestEngine.Start(_game);

        await Assert.That(static () => TestEngine.Start(Game2D.Mock(30, 30)))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task StartShouldRethrowTheExceptionThrownInInitialize()
    {
        InvalidOperationException thrown = new("The level file is missing.");
        _game.Initialize().Throws(thrown);

        InvalidOperationException rethrown = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Start(_game));

        await rethrown.Should().BeSameReferenceAs(thrown);
    }

    [Test]
    public async Task StartShouldStopTheNativeSessionWhenInitializeThrows()
    {
        _game.Initialize().Throws(new InvalidOperationException("The level file is missing."));

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Start(_game));

        await SDL3.WasInit(SDL_InitFlags.None).Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public void StartShouldLetAnotherGameStartWhenInitializeThrows()
    {
        _game.Initialize().Throws(new InvalidOperationException("The level file is missing."));

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Start(_game));

        Mock<Game2D> next = Game2D.Mock("next", 1280, 720);

        using RunningLoop loop = TestEngine.Start(next.Object);

        next.Initialize().WasCalled(Times.Once);
    }

    [Test]
    public async Task StartShouldStopTheNativeSessionWhenTheStartupLogThrows()
    {
        using ThrowingLogProvider broken = new(Category);
        using ILoggerFactory loggers = broken.Factory(LogLevel.Information);

        _ = Assert.ThrowsExactly<AggregateException>(() => TestEngine.Start(_game, loggers));

        await NativeSession.Started.Should().BeFalse();
    }

    [Test]
    public async Task StartShouldGiveTheNativeLogBackWhenTheStartupLogThrows()
    {
        using ThrowingLogProvider broken = new(Category);
        using ILoggerFactory loggers = broken.Factory(LogLevel.Information);

        _ = Assert.ThrowsExactly<AggregateException>(() => TestEngine.Start(_game, loggers));

        await SDLLog.OutputFunction().Should().BeEqualTo(SDLLog.DefaultOutputFunction());
    }

    [Test]
    public async Task StartShouldDrawInTheUnitsOfTheWindowWhenTheScalingIsDisabled()
    {
        using RunningLoop _ = TestEngine.Start(_game, _unscaled);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task StartShouldDrawInTheSizeOfTheGame()
    {
        using RunningLoop _ = TestEngine.Start(_dig, _largeWindow);

        await SDLRender.ReadGameSize(_dig.Object.Window).Should().BeEqualTo(new SizeI(320, 180));
    }

    [Test]
    public async Task StartShouldKeepTheProportionsOfTheGameByDefault()
    {
        using RunningLoop _ = TestEngine.Start(_game);

        await SDLRender.ReadPresentation(_game.Object.Window).Should().BeEqualTo(SDL_RendererLogicalPresentation.Letterbox);
    }

    [Test]
    public async Task StartShouldUseTheScalingOfTheOptions()
    {
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, Scaling = Scaling.IntegerScale };

        using RunningLoop _ = TestEngine.Start(_game, graphics);

        await SDLRender.ReadPresentation(_game.Object.Window).Should().BeEqualTo(SDL_RendererLogicalPresentation.IntegerScale);
    }

    [Test]
    public async Task StartShouldLeaveThePixelDensityToTheScaling()
    {
        using RunningLoop _ = TestEngine.Start(_game);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(Vector2.One);
    }

    [Test]
    public async Task StartShouldGiveTheNameOfTheGameToTheSystem()
    {
        AppContext.SetData(GameMetadata.Name, "Rubber Duck! Deluxe");

        using RunningLoop _ = TestEngine.Start(_game);

        string? name = SDLAppMetadata.Get(SDLAppMetadata.Name);

        await name.Should().BeEqualTo("Rubber Duck! Deluxe");
    }

    [Test]
    public async Task WindowShouldHaveTheTitleOfTheOptions()
    {
        WindowOptions options = new() { Title = "Rubber Duck!" };

        using RunningLoop _ = TestEngine.Start(_game, options);

        await _game.Object.Window.Title.Should().BeEqualTo("Rubber Duck!");
    }

    [Test]
    public async Task WindowShouldKeepTheTitleOfTheOptionsOverTheNameOfTheGame()
    {
        AppContext.SetData(GameMetadata.Name, "Rubber Duck! Deluxe");
        WindowOptions options = new() { Title = "Rubber Duck! Not Deluxe" };

        using RunningLoop _ = TestEngine.Start(_game, options);

        await _game.Object.Window.Title.Should().BeEqualTo("Rubber Duck! Not Deluxe");
    }

    [Test]
    public async Task WindowShouldHaveTheNameOfTheGameWhenTheOptionsHaveNoTitle()
    {
        AppContext.SetData(GameMetadata.Name, "Rubber Duck! Deluxe");

        using RunningLoop _ = TestEngine.Start(_game, new WindowOptions());

        await _game.Object.Window.Title.Should().BeEqualTo("Rubber Duck! Deluxe");
    }

    [Test]
    public async Task WindowShouldHaveNoTitleWhenTheOptionsHaveNoTitleAndTheGameNoName()
    {
        using RunningLoop _ = TestEngine.Start(_game, new WindowOptions());

        await _game.Object.Window.Title.Should().BeEmpty();
    }

    [Test]
    public async Task StartShouldGiveTheWindowToTheGame()
    {
        Window window = new();

        using RunningLoop _ = TestEngine.Start(_game, window, null);

        await _game.Object.Window.Should().BeSameReferenceAs(window);
    }

    [Test]
    public async Task StartShouldGiveTheWindowToTheGameBeforeInitialize()
    {
        Window window = new();
        Window? seen = null;

        _game.Initialize().Callback(() => seen = _game.Object.Window);

        using RunningLoop _ = TestEngine.Start(_game, window, null);

        await seen.Should().BeSameReferenceAs(window);
    }

    [Test]
    public async Task StartShouldGiveTheAssetsToTheGame()
    {
        AssetLibrary assets = new();

        using RunningLoop _ = TestEngine.Start(_game, assets);

        await _game.Object.Assets.Should().BeSameReferenceAs(assets);
    }

    [Test]
    public async Task StartShouldReadyTheAssetsBeforeInitialize()
    {
        Texture? loaded = null;
        _game.Initialize().Callback(() => loaded = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)));

        using RunningLoop _ = TestEngine.Start(_game);

        await loaded.Should().NotBeNull();
    }

    [Test]
    public async Task StartShouldLoadTexturesWithThePixelArtOfTheGraphicsOptions()
    {
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, PixelArt = true };
        bool pixelArt = false;

        _game.Initialize().Callback(() => pixelArt = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)).PixelArt);

        using RunningLoop _ = TestEngine.Start(_game, graphics);

        await pixelArt.Should().BeTrue();
    }

    [Test]
    public async Task StartShouldGiveTheKeyboardToTheGame()
    {
        Keyboard keyboard = new();

        using RunningLoop loop = TestEngine.Start(_game, keyboard, new Mouse());

        await _game.Object.Keyboard.Should().BeSameReferenceAs(keyboard);
    }

    [Test]
    public async Task StartShouldGiveTheMouseToTheGame()
    {
        Mouse mouse = new();

        using RunningLoop loop = TestEngine.Start(_game, new Keyboard(), mouse);

        await _game.Object.Mouse.Should().BeSameReferenceAs(mouse);
    }

    [Test]
    public async Task StartShouldGiveTheGamepadsToTheGame()
    {
        GamepadSeats gamepads = new();

        using RunningLoop loop = TestEngine.Start(_game, gamepads);

        await _game.Object.Gamepads.Should().BeSameReferenceAs(gamepads);
    }

    [Test]
    public async Task StartShouldGiveTheDeadZoneOfTheOptionsToEveryGamepad()
    {
        GamepadSeats gamepads = new();
        InputOptions input = new();
        input.Gamepads.DeadZone = 0.3f;

        using RunningLoop loop = TestEngine.Start(_game, gamepads, input);

        await gamepads.Min(static gamepad => gamepad.DeadZone).Should().BeEqualTo(0.3f);
    }

    [Test]
    public async Task StartShouldGiveTheRumbleStrengthOfTheOptionsToEveryGamepad()
    {
        GamepadSeats gamepads = new();
        InputOptions input = new();
        input.Gamepads.RumbleStrength = 0.3f;

        using RunningLoop loop = TestEngine.Start(_game, gamepads, input);

        await gamepads.Min(static gamepad => gamepad.RumbleStrength).Should().BeEqualTo(0.3f);
    }
}
