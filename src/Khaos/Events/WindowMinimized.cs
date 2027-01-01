// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window was minimized.
/// </summary>
/// <remarks>
/// <see cref="WindowRestored"/> comes when the window is back. Some Linux desktops never send this event, so pause on
/// <see cref="WindowFocusLost"/> too.
/// </remarks>
[KhaosEvent(SDL_EventType.WindowMinimized)]
public readonly record struct WindowMinimized;
