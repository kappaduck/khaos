// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window was hidden, by the game, or because the player went to another tab of the browser.
/// </summary>
/// <remarks>
/// <see cref="WindowShown"/> comes when the window is back.
/// </remarks>
[KhaosEvent(SDL_EventType.WindowHidden)]
public readonly record struct WindowHidden;
