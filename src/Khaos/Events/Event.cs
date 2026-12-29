// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Events;

/// <summary>
/// Something that happened to the game, such as a key pressed or the window resized.
/// </summary>
public readonly partial struct Event
{
    /// <summary>
    /// Gets a value indicating whether the player looked away from the game: another window took the keyboard, or the
    /// window is hidden or minimized.
    /// </summary>
    /// <remarks>
    /// Several of these can come one after the other, so a game sets its pause here and never switches it.
    /// </remarks>
    public bool PlayerLookedAway => this is WindowFocusLost or WindowHidden or WindowMinimized;
}
