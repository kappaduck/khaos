// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window moved to another screen.
/// </summary>
/// <param name="Display">The screen the window is on now, like <see cref="Window.Display"/>.</param>
[KhaosEvent(SDL_EventType.WindowDisplayChanged)]
public readonly record struct WindowDisplayChanged(Display Display)
{
    internal WindowDisplayChanged(in SDL_WindowEvent native) : this(new Display((uint)native.Data1))
    {
    }
}
