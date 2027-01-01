// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// One player of a game that several people play together, with their actions and their gamepad.
/// </summary>
/// <remarks>
/// Player 0 also has the keyboard and the mouse, until <see cref="TakeKeyboard"/> gives them to another one. A player
/// is there for the whole game, so you can keep it.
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
    /// The actions of this player, such as <c>Players[0].Actions.Jump</c>.
    /// </summary>
    public InputActions Actions { get; }

    /// <summary>
    /// Whether this player has something to play with, a gamepad or the keyboard.
    /// </summary>
    public bool Connected => _table.KeyboardSeat == Seat || Gamepad.Connected;

    /// <summary>
    /// The gamepad of this player.
    /// </summary>
    public Gamepad Gamepad { get; }

    /// <summary>
    /// The number of the player, from 0. It is also the seat of their gamepad.
    /// </summary>
    public int Seat => Gamepad.Seat;

    /// <summary>
    /// Gives the keyboard and the mouse to this player, and takes them from the one who had them.
    /// </summary>
    /// <remarks>
    /// With <c>Players[1].TakeKeyboard()</c>, two people can play with one keyboard and one gamepad.
    /// </remarks>
    public void TakeKeyboard() => _table.GiveKeyboardTo(Seat);
}
