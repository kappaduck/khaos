// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// An input action that reads from -1 to 1, such as steering, or from 0 to 1, such as a trigger.
/// </summary>
/// <remarks>
/// When several bindings move at once, the one that pushes furthest gives the value: a key held beats a stick pushed
/// halfway, and nothing adds up past 1.
/// </remarks>
public readonly struct InputAxis
{
    private readonly int _action;
    private readonly int _slot;
    private readonly InputActionTable? _table;

    internal InputAxis(InputActionTable table, int slot, int action)
    {
        _table = table;
        _slot = slot;
        _action = action;
    }

    /// <summary>
    /// Gets the keys, buttons and axes that drive the action, the ones it started with or the ones of <see cref="Rebind"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public ReadOnlySpan<InputBinding> Bindings => Table.BindingsOf(_action);

    /// <summary>
    /// Gets the name of the action, such as "Steer", as the enum and the settings spell it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public string Name => Table.NameOf(_action);

    /// <summary>
    /// Gets where the action is right now, from -1 to 1. A stick has its dead zone removed, and a key reads 0 or 1.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public float Value => Table.AxisValue(_slot, _action);

    private InputActionTable Table => _table ?? throw new InvalidOperationException("This axis is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");

    /// <summary>
    /// Replaces the bindings of the action, for every player, until the game closes.
    /// </summary>
    /// <param name="bindings">
    /// The new bindings: a key or a button (0 to 1), two keys or two buttons (-1 to 1), or an axis of a gamepad. None
    /// leaves the action unbound.
    /// </param>
    /// <exception cref="ArgumentException">A binding is a button of the mouse, a stick, or four keys or buttons.</exception>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public void Rebind(params ReadOnlySpan<InputBinding> bindings) => Table.Rebind(_action, bindings);

    /// <summary>
    /// Gives the action back the bindings the game started with, the ones of its enum or of the settings.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public void ResetBindings() => Table.ResetBindings(_action);

    /// <summary>
    /// Describes the action for the debugger and the logs, such as <c>Steer: -0.5</c>.
    /// </summary>
    /// <returns>The name of the action and its value.</returns>
    public override string ToString() => _table is null ? "InputAxis, empty" : $"{Name}: {Value}";
}
