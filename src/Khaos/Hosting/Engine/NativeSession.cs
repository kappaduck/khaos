// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed partial class NativeSession : IDisposable
{
    private static bool _started;
    private bool _disposed;

    private NativeSession()
    {
    }

    internal static bool Started => _started;

    public void Dispose()
    {
        if (!Interlocked.Exchange(ref _disposed, true))
            Stop();
    }

    internal static NativeSession Start(AppMetadata metadata, EngineOptions engine, ILogger logger)
    {
        if (Interlocked.CompareExchange(ref _started, true, false))
            throw new InvalidOperationException("The native session is already started. Dispose it before starting it again.");

        try
        {
            SetMetadata(metadata);

            VideoDriver chosen = ChooseVideoDriver(engine.VideoDriver, logger);
            NativeHints.SetDefault(SDL3.JoystickDirectInput, "0");
            NativeHints.Apply(engine.Native, logger);

            if (!OperatingSystem.IsBrowser())
                NativeHints.Force(SDL3.NoSignalHandlers, "1");

            Init(chosen, logger);
        }
        catch
        {
            Stop();
            throw;
        }

        return new NativeSession();
    }

    internal static bool StartGamepads(GamepadOptions options, ILogger logger)
    {
        if (SDL3.Failed(SDL3.InitSubSystem(SDL_InitFlags.Gamepad), out string? reason))
        {
            GamepadsUnavailable(logger, reason);
            return false;
        }

        string? mappings = options.MappingsPath;

        if (mappings is null)
            return true;

        int added = SDL3.AddGamepadMappingsFromFile(Path.Combine(AppContext.BaseDirectory, mappings));

        if (SDL3.Failed(added >= 0, out reason))
        {
            MappingsNotRead(logger, mappings, reason);
        }
        else
        {
            MappingsRead(logger, mappings, added);
        }

        return true;
    }

    private static void Stop()
    {
        SDL3.Quit();

        CustomEventRegistry.ReleaseAll();
        Display.ForgetAll();

        _ = Interlocked.Exchange(ref _started, false);
    }

    private static void SetMetadata(AppMetadata metadata)
    {
        Set(SDL3.AppMetadataName, metadata.Name);
        Set(SDL3.AppMetadataVersion, metadata.Version);
        Set(SDL3.AppMetadataIdentifier, metadata.Identifier);
        Set(SDL3.AppMetadataCreator, metadata.Creator);
        Set(SDL3.AppMetadataCopyright, metadata.Copyright);
        Set(SDL3.AppMetadataUrl, metadata.Url?.AbsoluteUri);
        Set(SDL3.AppMetadataType, "game");

        static void Set(string property, string? value)
        {
            if (value is null)
                return;

            SDL3.ThrowIfFailed(SDL3.SetAppMetadataProperty(property, value));
        }
    }

    private static VideoDriver ChooseVideoDriver(VideoDriver driver, ILogger logger)
    {
        if (driver == VideoDriver.Auto)
            return VideoDriver.Auto;

        return NativeHints.TrySet(SDL3.VideoDriver, driver.Name, logger) ? driver : VideoDriver.Auto;
    }

    private static void Init(VideoDriver chosen, ILogger logger)
    {
        if (chosen != VideoDriver.Auto)
        {
            if (!SDL3.Failed(SDL3.Init(SDL_InitFlags.Video), out string? reason))
                return;

            VideoDriverMissing(logger, chosen.Name, reason);
            NativeHints.Reset(SDL3.VideoDriver);
        }

        SDL3.ThrowIfFailed(SDL3.Init(SDL_InitFlags.Video));
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The gamepads could not start ({Reason}). The game runs without them.")]
    private static partial void GamepadsUnavailable(ILogger logger, string reason);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The gamepad mappings of {Path} could not be read ({Reason}). The game runs without them.")]
    private static partial void MappingsNotRead(ILogger logger, string path, string reason);

    [LoggerMessage(Level = LogLevel.Information, Message = "The gamepad mappings of {Path} added {Count} gamepad(s) Khaos did not know.")]
    private static partial void MappingsRead(ILogger logger, string path, int count);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The setting engine:videoDriver asks for {Driver}, which this computer does not support ({Reason}). Khaos picks another one.")]
    private static partial void VideoDriverMissing(ILogger logger, string driver, string reason);
}
