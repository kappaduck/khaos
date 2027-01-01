// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The mouse left the window. When the player holds a button, it comes once the button is up.
/// </summary>
[KhaosEvent(SDL_EventType.WindowMouseLeave)]
public readonly record struct MouseExited;
