// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window got the focus, so the game receives the keys.
/// </summary>
[KhaosEvent(SDL_EventType.WindowFocusGained)]
public readonly record struct WindowFocusGained;
