// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window went to another screen.
/// </summary>
/// <param name="Display">The screen that the window is on now, as in <see cref="Window.Display"/>.</param>
[KhaosEvent(SDL_EventType.WindowDisplayChanged)]
public readonly record struct WindowDisplayChanged(Display Display)
{
    internal WindowDisplayChanged(in SDL_WindowEvent native) : this(new Display((uint)native.Data1))
    {
    }
}
