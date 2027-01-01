// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// An action that goes from -1 to 1, such as steering.
/// </summary>
/// <remarks>
/// When the player uses several of its keys and sticks at once, the one that goes furthest wins.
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
    /// The keys, the buttons and the sticks that drive the action now.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public ReadOnlySpan<InputBinding> Bindings => Table.BindingsOf(_action);

    /// <summary>
    /// The name of the action, such as "Steer".
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public string Name => Table.NameOf(_action);

    /// <summary>
    /// Where the action is, from -1 to 1. A trigger or a single key goes from 0 to 1.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public float Value => Table.AxisValue(_slot, _action);

    private InputActionTable Table => _table ?? throw new InvalidOperationException("This axis is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");

    /// <summary>
    /// Changes the keys of the action, for every player, until the game closes.
    /// </summary>
    /// <param name="bindings">
    /// The new ones, each a key, a button, two keys, two buttons, or one direction of a stick. Without any, nothing
    /// drives the action.
    /// </param>
    /// <exception cref="ArgumentException">One of them cannot be used for an axis, such as a button of the mouse.</exception>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public void Rebind(params ReadOnlySpan<InputBinding> bindings) => Table.Rebind(_action, bindings);

    /// <summary>
    /// Gives the action back the keys that it had when the game started.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public void ResetBindings() => Table.ResetBindings(_action);

    /// <summary>
    /// Describes the action for the logs, such as <c>Steer: -0.5</c>.
    /// </summary>
    /// <returns>The name of the action and its value.</returns>
    public override string ToString() => _table is null ? "InputAxis, empty" : $"{Name}: {Value}";
}
