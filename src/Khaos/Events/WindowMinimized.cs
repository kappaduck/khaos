// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window was minimized to the taskbar. <see cref="WindowRestored"/> follows when it comes back. Some Linux
/// desktops never report it, so pause on <see cref="WindowFocusLost"/> too.
/// </summary>
[KhaosEvent(SDL_EventType.WindowMinimized)]
public readonly record struct WindowMinimized;
