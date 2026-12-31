// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using TUnit.Core.Enums;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class NativeSessionTests : IDisposable
{
    private const SDL_InitFlags InitializedSubsystems = SDL_InitFlags.Video | SDL_InitFlags.Events;
    private const string MissingDriver = "khaos-missing";

    private static readonly AppMetadata _metadata = new()
    {
        Name = "Rubber Duck!",
        Version = "1.0.0",
        Identifier = "com.kappaduck.rubber.duck",
        Creator = "KappaDuck",
        Copyright = "Copyright (c) KappaDuck",
        Url = new Uri("https://github.com/kappaduck/rubber-duck")
    };

    private readonly EngineOptions _options = new();

    public void Dispose()
    {
        SDLEnvironment.Unset(NativeNames.AllowScreenSaver);
        SDLEnvironment.Unset(NativeNames.JoystickDirectInput);
        SDLEnvironment.Unset(NativeNames.NoSignalHandlers);
    }

    [Test]
    public async Task StartShouldApplyANativeSettingBeforeInit()
    {
        _options.Native[NativeNames.AllowScreenSaver] = "1";
        using NativeSession _ = TestEngine.StartSession(_metadata, _options);

        await SDLVideo.ScreenSaverEnabled().Should().BeTrue();
    }

    [Test]
    public async Task StartShouldLetAnEnvironmentVariableWinOverANativeSetting()
    {
        SDLEnvironment.Set(NativeNames.AllowScreenSaver, "0");

        _options.Native[NativeNames.AllowScreenSaver] = "1";
        using NativeSession _ = TestEngine.StartSession(_metadata, _options);

        await SDLVideo.ScreenSaverEnabled().Should().BeFalse();
    }

    [Test]
    public async Task StartShouldKeepTheSignalHandlersOfSDLOffWhateverTheEnvironmentSays()
    {
        SDLEnvironment.Set(NativeNames.NoSignalHandlers, "0");

        using NativeSession _ = TestEngine.StartSession(_metadata);

        await SDLHints.Get(NativeNames.NoSignalHandlers).Should().BeEqualTo("1");
    }

    [Test]
    public async Task StartShouldTurnDirectInputOff()
    {
        using NativeSession _ = TestEngine.StartSession(_metadata);

        await SDLHints.Get(NativeNames.JoystickDirectInput).Should().BeEqualTo("0");
    }

    [Test]
    public async Task StartShouldLetANativeSettingTurnDirectInputBackOn()
    {
        _options.Native[NativeNames.JoystickDirectInput] = "1";
        using NativeSession _ = TestEngine.StartSession(_metadata, _options);

        await SDLHints.Get(NativeNames.JoystickDirectInput).Should().BeEqualTo("1");
    }

    [Test]
    public async Task StartShouldLetAnEnvironmentVariableTurnDirectInputBackOn()
    {
        SDLEnvironment.Set(NativeNames.JoystickDirectInput, "1");

        using NativeSession _ = TestEngine.StartSession(_metadata);

        await SDLHints.Get(NativeNames.JoystickDirectInput).Should().BeEqualTo("1");
    }

    [Test]
    [RealScreenOnly]
    [RunOn(OS.Windows)]
    public async Task StartShouldFallBackWhenTheVideoDriverIsMissing()
    {
        _options.VideoDriver = VideoDriver.Wayland;
        using NativeSession _ = TestEngine.StartSession(_metadata, _options);

        await SDL3.GetCurrentVideoDriver().Should().BeEqualTo(NativeNames.WindowsVideoDriver);
    }

    [Test]
    [OffscreenOnly]
    public async Task StartShouldLetAnEnvironmentVariableWinOverTheVideoDriver()
    {
        _options.VideoDriver = VideoDriver.X11;
        using NativeSession _ = TestEngine.StartSession(_metadata, _options);

        await SDL3.GetCurrentVideoDriver().Should().BeEqualTo(NativeNames.OffscreenVideoDriver);
    }

    [Test]
    [RealScreenOnly]
    public async Task StartShouldUseTheVideoDriver()
    {
        _options.VideoDriver = VideoDriver.Offscreen;
        using NativeSession _ = TestEngine.StartSession(_metadata, _options);

        await SDL3.GetCurrentVideoDriver().Should().BeEqualTo(NativeNames.OffscreenVideoDriver);
    }

    [Test]
    public async Task StartShouldInitializeVideo()
    {
        using NativeSession _ = TestEngine.StartSession(_metadata);

        SDL_InitFlags initialized = SDL3.WasInit(InitializedSubsystems);

        await initialized.Should().BeEqualTo(InitializedSubsystems);
    }

    [Test]
    public async Task StartShouldSetTheAppMetadata()
    {
        using NativeSession _ = TestEngine.StartSession(_metadata);

        string? name = SDLAppMetadata.Get(SDLAppMetadata.Name);
        string? version = SDLAppMetadata.Get(SDLAppMetadata.Version);
        string? identifier = SDLAppMetadata.Get(SDLAppMetadata.Identifier);
        string? creator = SDLAppMetadata.Get(SDLAppMetadata.Creator);
        string? copyright = SDLAppMetadata.Get(SDLAppMetadata.Copyright);
        string? url = SDLAppMetadata.Get(SDLAppMetadata.Url);
        string? type = SDLAppMetadata.Get(SDLAppMetadata.Type);

        await name.Should().BeEqualTo(_metadata.Name);
        await version.Should().BeEqualTo(_metadata.Version);
        await identifier.Should().BeEqualTo(_metadata.Identifier);
        await creator.Should().BeEqualTo(_metadata.Creator);
        await copyright.Should().BeEqualTo(_metadata.Copyright);
        await url.Should().BeEqualTo("https://github.com/kappaduck/rubber-duck");
        await type.Should().BeEqualTo("game");
    }

    [Test]
    public async Task StartShouldTurnOffTheSignalHandlersOfSDL()
    {
        using NativeSession _ = TestEngine.StartSession(_metadata);

        string? hint = SDLHints.Get(NativeNames.NoSignalHandlers);

        await hint.Should().BeEqualTo("1");
    }

    [Test]
    public async Task StartShouldLeaveUnsetMetadataEmpty()
    {
        using NativeSession _ = TestEngine.StartSession(_metadata with { Version = null });

        string? version = SDLAppMetadata.Get(SDLAppMetadata.Version);

        await version.Should().BeNull();
    }

    [Test]
    public async Task StartShouldThrowWhenTheNativeSessionIsAlreadyStarted()
    {
        using NativeSession _ = TestEngine.StartSession(_metadata);

        Action startAgain = static () =>
        {
            using NativeSession _ = TestEngine.StartSession(_metadata);
        };

        await startAgain.Should().ThrowExactly<InvalidOperationException>();
    }

    [Test]
    public async Task StartShouldThrowAPlatformExceptionWhenTheVideoDriverIsMissing()
    {
        SDLHints.UseVideoDriver(MissingDriver);

        PlatformException exception = Assert.ThrowsExactly<PlatformException>(static () =>
        {
            using NativeSession _ = TestEngine.StartSession(_metadata);
        });

        await exception.Message.Should().EndWith($" failed: {MissingDriver} not available");
    }

    [Test]
    public async Task StartShouldLeaveNothingInitializedWhenInitFails()
    {
        SDLHints.UseVideoDriver(MissingDriver);

        _ = Assert.ThrowsExactly<PlatformException>(static () =>
        {
            using NativeSession _ = TestEngine.StartSession(_metadata);
        });

        SDL_InitFlags initialized = SDL3.WasInit(SDL_InitFlags.None);

        await initialized.Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public async Task StartShouldSucceedAfterAFailedStart()
    {
        SDLHints.UseVideoDriver(MissingDriver);

        _ = Assert.ThrowsExactly<PlatformException>(static () =>
        {
            using NativeSession _ = TestEngine.StartSession(_metadata);
        });

        using NativeSession session = TestEngine.StartSession(_metadata);

        SDL_InitFlags initialized = SDL3.WasInit(InitializedSubsystems);

        await initialized.Should().BeEqualTo(InitializedSubsystems);
    }

    [Test]
    public async Task DisposeShouldQuitEverySubsystem()
    {
        NativeSession session = TestEngine.StartSession(_metadata);

        session.Dispose();

        SDL_InitFlags started = SDL3.WasInit(SDL_InitFlags.None);
        await started.Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public async Task DisposeShouldBeSafeToCallTwice()
    {
        NativeSession session = TestEngine.StartSession(_metadata);
        session.Dispose();

        await Assert.That(session.Dispose)
                    .ThrowsNothing();
    }

    [Test]
    public async Task DisposeShouldNotStopANativeSessionStartedAfterIt()
    {
        NativeSession first = TestEngine.StartSession(_metadata);
        first.Dispose();

        using NativeSession second = TestEngine.StartSession(_metadata);
        first.Dispose();

        SDL_InitFlags initialized = SDL3.WasInit(InitializedSubsystems);
        await initialized.Should().BeEqualTo(InitializedSubsystems);
    }

    [Test]
    public async Task StartedShouldBeTrueWhileASessionIsStarted()
    {
        using NativeSession _ = TestEngine.StartSession(_metadata);

        await NativeSession.Started.Should().BeTrue();
    }

    [Test]
    public async Task IsStartedShouldBeFalseOnceTheSessionIsDisposed()
    {
        NativeSession session = TestEngine.StartSession(_metadata);

        session.Dispose();

        await NativeSession.Started.Should().BeFalse();
    }
}
