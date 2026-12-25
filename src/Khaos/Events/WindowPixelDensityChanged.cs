// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window now has more or fewer real pixels for each logical unit, because the player moved it to another screen
/// or changed the scale setting of their screen.
/// </summary>
/// <param name="PixelDensity">The new number of real pixels per logical unit, like <see cref="Window.PixelDensity"/>.</param>
[KhaosEvent(SDL_EventType.WindowDisplayScaleChanged)]
public readonly record struct WindowPixelDensityChanged(float PixelDensity)
{
    internal WindowPixelDensityChanged(in SDL_WindowEvent _, in EventContext context) : this(context.PixelDensity)
    {
    }
}
