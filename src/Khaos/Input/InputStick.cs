// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// An input action that reads a direction, such as moving: four keys, four buttons or a stick of a gamepad.
/// </summary>
/// <remarks>
/// When several bindings move at once, the one that pushes furthest gives the direction: the keys beat a stick pushed
/// halfway, and nothing adds up past a length of 1.
/// </remarks>
public readonly struct InputStick
{
    private readonly int _action;
    private readonly int _slot;
    private readonly InputActionTable? _table;

    internal InputStick(InputActionTable table, int slot, int action)
    {
        _table = table;
        _slot = slot;
        _action = action;
    }

    /// <summary>
    /// Gets the keys, buttons and sticks that drive the action, the ones it started with or the ones of <see cref="Rebind"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public ReadOnlySpan<InputBinding> Bindings => Table.BindingsOf(_action);

    /// <summary>
    /// Gets the name of the action, such as "Move", as the enum and the settings spell it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public string Name => Table.NameOf(_action);

    /// <summary>
    /// Gets one step each time the player pushes a direction, for a game on a grid, and none while the direction is held.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public InputStep Step => Table.StepOf(_slot, _action);

    /// <summary>
    /// Gets the direction right now, each axis from -1 to 1 and a length of at most 1. X is positive to the right and Y
    /// is positive downward, as on the screen.
    /// </summary>
    /// <remarks>
    /// Two keys held in a diagonal give a length of 1, not more, so moving diagonally is not faster.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public Vector2 Value => Table.StickValue(_slot, _action);

    private InputActionTable Table => _table ?? throw new InvalidOperationException("This stick is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");

    /// <summary>
    /// Replaces the bindings of the action, for every player, until the game closes.
    /// </summary>
    /// <param name="bindings">The new bindings: four keys, four buttons, or a stick of a gamepad. None leaves the action unbound.</param>
    /// <exception cref="ArgumentException">A binding is a single key or button, an axis, or two keys or buttons.</exception>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public void Rebind(params ReadOnlySpan<InputBinding> bindings) => Table.Rebind(_action, bindings);

    /// <summary>
    /// Gives the action back the bindings the game started with, the ones of its enum or of the settings.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public void ResetBindings() => Table.ResetBindings(_action);

    /// <summary>
    /// Gets one step each time the player pushes a direction, then one more at each interval while it is held.
    /// </summary>
    /// <param name="interval">The time between two steps, on the clock of the game.</param>
    /// <returns>The step to make now, or none.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The interval is zero or less.</exception>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public InputStep StepEvery(TimeSpan interval)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero);

        return Table.StepOf(_slot, _action, (float)interval.TotalSeconds);
    }

    /// <summary>
    /// Describes the action for the debugger and the logs, such as <c>Move: &lt;0.7, 0&gt;</c>.
    /// </summary>
    /// <returns>The name of the action and its value.</returns>
    public override string ToString() => _table is null ? "InputStick, empty" : $"{Name}: {Value}";
}
