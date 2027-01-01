// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// An action that is a direction, such as walking.
/// </summary>
/// <remarks>
/// When the player uses several of its keys and sticks at once, the one that goes furthest wins.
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
    /// The keys, the buttons and the sticks that drive the action now.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public ReadOnlySpan<InputBinding> Bindings => Table.BindingsOf(_action);

    /// <summary>
    /// The name of the action, such as "Move".
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public string Name => Table.NameOf(_action);

    /// <summary>
    /// One step each time the player pushes a direction, for a game on a grid.
    /// </summary>
    /// <remarks>
    /// While the player holds the direction, there is no other step. <see cref="StepEvery"/> gives more of them.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public InputStep Step => Table.StepOf(_slot, _action);

    /// <summary>
    /// The direction, with a length of 1 at most. X is positive to the right, and Y is positive down, as on the screen.
    /// </summary>
    /// <remarks>
    /// Two keys held together have a length of 1 too, so a diagonal is not faster.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public Vector2 Value => Table.StickValue(_slot, _action);

    private InputActionTable Table => _table ?? throw new InvalidOperationException("This stick is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");

    /// <summary>
    /// Changes the keys of the action, for every player, until the game closes.
    /// </summary>
    /// <param name="bindings">
    /// The new ones, each four keys, four buttons, or a stick of a gamepad. Without any, nothing drives the action.
    /// </param>
    /// <exception cref="ArgumentException">One of them cannot be used for a stick, such as a single key.</exception>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public void Rebind(params ReadOnlySpan<InputBinding> bindings) => Table.Rebind(_action, bindings);

    /// <summary>
    /// Gives the action back the keys that it had when the game started.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public void ResetBindings() => Table.ResetBindings(_action);

    /// <summary>
    /// Gives one step when the player pushes a direction, then one more each time the interval passes while they hold
    /// it.
    /// </summary>
    /// <param name="interval">The time between two steps.</param>
    /// <returns>The step to take now, or none.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="interval"/> is zero or negative.</exception>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public InputStep StepEvery(TimeSpan interval)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero);

        return Table.StepOf(_slot, _action, (float)interval.TotalSeconds);
    }

    /// <summary>
    /// Describes the action for the logs, such as <c>Move: &lt;0.7, 0&gt;</c>.
    /// </summary>
    /// <returns>The name of the action and its value.</returns>
    public override string ToString() => _table is null ? "InputStick, empty" : $"{Name}: {Value}";
}
