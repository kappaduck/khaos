// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A key went down. It comes once, even when the player holds the key.
/// </summary>
/// <param name="Code">The key, by its place on the keyboard, whatever the language of the keyboard.</param>
[KhaosEvent(SDL_EventType.KeyDown)]
public readonly record struct KeyPressed(Scancode Code)
{
    internal KeyPressed(in SDL_KeyboardEvent native) : this((Scancode)native.Scancode)
    {
    }
}
