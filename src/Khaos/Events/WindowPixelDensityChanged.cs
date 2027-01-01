// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The pixel density of the window changed, because it went to another screen or the player changed the scale of the
/// screen.
/// </summary>
/// <param name="PixelDensity">
/// How many real pixels one logical unit takes now, as in <see cref="Window.PixelDensity"/>.
/// </param>
[KhaosEvent(SDL_EventType.WindowDisplayScaleChanged)]
public readonly record struct WindowPixelDensityChanged(float PixelDensity)
{
    internal WindowPixelDensityChanged(in SDL_WindowEvent _, in EventContext context) : this(context.PixelDensity)
    {
    }
}
