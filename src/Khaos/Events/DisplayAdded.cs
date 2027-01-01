// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A screen was connected.
/// </summary>
/// <param name="Display">The new screen.</param>
[KhaosEvent(SDL_EventType.DisplayAdded)]
public readonly record struct DisplayAdded(Display Display)
{
    internal DisplayAdded(in SDL_DisplayEvent native) : this(new Display(native.DisplayID))
    {
    }
}
