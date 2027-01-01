// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A screen was disconnected.
/// </summary>
/// <remarks>
/// You can only compare it with a <see cref="Windowing.Display"/> that you kept, since the screen is gone.
/// </remarks>
/// <param name="Display">The screen that is gone.</param>
[KhaosEvent(SDL_EventType.DisplayRemoved)]
public readonly record struct DisplayRemoved(Display Display)
{
    internal DisplayRemoved(in SDL_DisplayEvent native) : this(new Display(native.DisplayID))
    {
    }
}
