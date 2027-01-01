// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The player asked to close the game, such as with the close button of the window or with Alt+F4.
/// </summary>
/// <remarks>
/// <see cref="Game2D.OnQuitRequested"/> comes right after, and closes the game by default.
/// </remarks>
[KhaosEvent(SDL_EventType.Quit)]
public readonly record struct QuitRequested;
