// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window became visible: when it opens, and when it comes back after <see cref="WindowHidden"/>.
/// </summary>
[KhaosEvent(SDL_EventType.WindowShown)]
public readonly record struct WindowShown;
