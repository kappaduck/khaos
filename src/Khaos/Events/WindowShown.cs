// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window is on the screen, because it opened or because it came back after <see cref="WindowHidden"/>.
/// </summary>
[KhaosEvent(SDL_EventType.WindowShown)]
public readonly record struct WindowShown;
