// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;
using System.ComponentModel;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// The input actions of the game, such as jump or move, read from every device or from one player.
/// </summary>
/// <remarks>
/// Each value of the enum marked <see cref="InputActionsAttribute"/> becomes a property here, such as
/// <c>Actions.Jump</c>.
/// </remarks>
public sealed class InputActions
{
    private readonly int _slot;
    private readonly InputActionTable _table;

    internal InputActions(InputActionTable table, int slot)
    {
        _table = table;
        _slot = slot;
    }

    /// <summary>
    /// Gets a value indicating whether any key or button went down since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>, even one that drives no action. A stick, a trigger and the wheel do not count.
    /// </summary>
    public bool AnyPressed => _table.AnyPressed(_slot);

    /// <summary>
    /// Reads an action that reads from -1 to 1. The properties Khaos writes for the actions call it; use them instead.
    /// </summary>
    /// <param name="action">The place of the action in its enum, from 0.</param>
    /// <returns>The action.</returns>
    /// <exception cref="InvalidOperationException">The action is not an axis, or the game has no action at that place.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public InputAxis Axis(int action)
    {
        _table.ThrowUnlessKind(action, InputActionKind.Axis);

        return new InputAxis(_table, _slot, action);
    }

    /// <summary>
    /// Reads an action that is held or not. The properties Khaos writes for the actions call it; use them instead.
    /// </summary>
    /// <param name="action">The place of the action in its enum, from 0.</param>
    /// <returns>The action.</returns>
    /// <exception cref="InvalidOperationException">The action is not a button, or the game has no action at that place.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public InputButton Button(int action)
    {
        _table.ThrowUnlessKind(action, InputActionKind.Button);

        return new InputButton(_table, _slot, action);
    }

    /// <summary>
    /// Reads an action that reads a direction. The properties Khaos writes for the actions call it; use them instead.
    /// </summary>
    /// <param name="action">The place of the action in its enum, from 0.</param>
    /// <returns>The action.</returns>
    /// <exception cref="InvalidOperationException">The action is not a stick, or the game has no action at that place.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public InputStick Stick(int action)
    {
        _table.ThrowUnlessKind(action, InputActionKind.Stick);

        return new InputStick(_table, _slot, action);
    }
}
