// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Events;

/// <summary>
/// Something that just happened, such as a key that goes down or a window that changes size.
/// <see cref="Game2D.OnEvent"/> receives it.
/// </summary>
public readonly partial struct Event
{
    /// <summary>
    /// Whether the player looked away, because another window has the focus or this one is hidden or minimized. It is a
    /// good time to pause.
    /// </summary>
    /// <remarks>
    /// Several of these events can come in a row, so always open the pause here, and never switch it.
    /// </remarks>
    public bool PlayerLookedAway => this is WindowFocusLost or WindowHidden or WindowMinimized;
}
