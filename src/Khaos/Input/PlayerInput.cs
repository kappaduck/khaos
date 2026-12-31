// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// What one player holds in a game played together, the gamepad of a seat and the input actions read from it.
/// </summary>
/// <remarks>
/// Player 0 also has the keyboard and the mouse, until another one takes them with <see cref="TakeKeyboard"/>. It lasts for
/// the whole game, so a class of the game can keep it.
/// </remarks>
public sealed class PlayerInput
{
    private readonly InputActionTable _table;

    internal PlayerInput(InputActionTable table, Gamepad gamepad)
    {
        _table = table;

        Gamepad = gamepad;
        Actions = new InputActions(table, gamepad.Seat);
    }

    /// <summary>
    /// Gets the input actions of this player, read from the gamepad of its seat, and from the keyboard and the mouse when it
    /// has them.
    /// </summary>
    public InputActions Actions { get; }

    /// <summary>
    /// Gets a value indicating whether this player has something to play with, the keyboard or a connected gamepad.
    /// </summary>
    public bool Connected => _table.KeyboardSeat == Seat || Gamepad.Connected;

    /// <summary>
    /// Gets the gamepad in the seat of this player, the same as <c>Gamepads[Seat]</c>.
    /// </summary>
    public Gamepad Gamepad { get; }

    /// <summary>
    /// Gets the seat of the player, from 0, which is also its number: player 0 sits in seat 0.
    /// </summary>
    public int Seat => Gamepad.Seat;

    /// <summary>
    /// Gives the keyboard and the mouse to this player. The one who had them keeps the gamepad of its seat.
    /// </summary>
    /// <remarks>
    /// <c>Players[1].TakeKeyboard()</c> lets two people play with one keyboard and one gamepad.
    /// </remarks>
    public void TakeKeyboard() => _table.GiveKeyboardTo(Seat);
}
