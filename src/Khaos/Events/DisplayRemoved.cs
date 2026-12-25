// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A screen was disconnected from the computer while the game runs.
/// </summary>
/// <remarks>
/// The screen is gone, so only compare it with a <see cref="Windowing.Display"/> the game kept.
/// </remarks>
/// <param name="Display">The screen that left.</param>
[KhaosEvent(SDL_EventType.DisplayRemoved)]
public readonly record struct DisplayRemoved(Display Display)
{
    internal DisplayRemoved(in SDL_DisplayEvent native) : this(new Display(native.DisplayID))
    {
    }
}
