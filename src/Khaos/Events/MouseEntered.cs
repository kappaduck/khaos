// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The mouse came over the window.
/// </summary>
[KhaosEvent(SDL_EventType.WindowMouseEnter)]
public readonly record struct MouseEntered;
