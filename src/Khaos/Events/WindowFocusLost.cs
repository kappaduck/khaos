// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The window lost the focus, such as when the player goes to another app. It is a good time to pause.
/// </summary>
[KhaosEvent(SDL_EventType.WindowFocusLost)]
public readonly record struct WindowFocusLost;
