// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed class FramePacing(GraphicsOptions graphics, LoopOptions loop, ILogger logger)
{
    private const string WaitForEvents = "waitevent";

    private readonly string _frameRate = graphics.MaxFrameRate.ToString(CultureInfo.InvariantCulture);
    private readonly bool _pauseWhenMinimized = loop.PauseWhenMinimized;

    private PauseCause _causes;

    internal bool Paused => _causes != PauseCause.None;

    internal void Limit() => _ = NativeHints.TrySet(SDL3.MainCallbackRate, _frameRate, logger);

    internal bool Pause(PauseCause cause)
    {
        if (!_pauseWhenMinimized)
            return false;

        bool wasPaused = Paused;
        _causes |= cause;

        if (wasPaused)
            return false;

        NativeHints.Force(SDL3.MainCallbackRate, WaitForEvents);
        return true;
    }

    internal bool Resume(PauseCause cause)
    {
        if (!Paused)
            return false;

        _causes &= ~cause;

        if (Paused)
            return false;

        NativeHints.Reset(SDL3.MainCallbackRate);
        Limit();

        return true;
    }
}
