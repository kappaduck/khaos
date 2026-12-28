// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The mouse left the window. While a button is held, it leaves once the button is up.
/// </summary>
[KhaosEvent(SDL_EventType.WindowMouseLeave)]
public readonly record struct MouseExited;
