// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A notch of the wheel of the mouse, as a button of an action. To zoom, read <see cref="Mouse.Wheel"/> instead.
/// </summary>
public enum MouseWheel
{
    /// <summary>One notch away from the player.</summary>
    Up = 0,

    /// <summary>One notch toward the player.</summary>
    Down = 1
}
