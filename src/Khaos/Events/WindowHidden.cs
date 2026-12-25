// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window was hidden, by the game or, in the browser, because the player switched to another tab.
/// <see cref="WindowShown"/> follows when it comes back.
/// </summary>
[KhaosEvent(SDL_EventType.WindowHidden)]
public readonly record struct WindowHidden;
