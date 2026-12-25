// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The player asked to close the game, with the close button of the window, Alt+F4 or Ctrl+C. Once <c>OnEvent</c>
/// returns, Khaos calls <c>OnQuitRequested</c>, which exits by default.
/// </summary>
[KhaosEvent(SDL_EventType.Quit)]
public readonly record struct QuitRequested;
