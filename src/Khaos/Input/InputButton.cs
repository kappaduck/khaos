// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// An action that is down or up, such as a jump.
/// </summary>
/// <remarks>
/// Read it in <see cref="Game2D.FixedUpdate"/>, <see cref="Game2D.Update"/> or <see cref="Game2D.Draw"/>. Two of its
/// keys held together count as one press.
/// </remarks>
public readonly struct InputButton
{
    private readonly int _action;
    private readonly int _slot;
    private readonly InputActionTable? _table;

    internal InputButton(InputActionTable table, int slot, int action)
    {
        _table = table;
        _slot = slot;
        _action = action;
    }

    /// <summary>
    /// The keys and the buttons that drive the action now.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public ReadOnlySpan<InputBinding> Bindings => Table.BindingsOf(_action);

    /// <summary>
    /// How long the player has held the action, in seconds of the game. It is 0 when the action is up.
    /// </summary>
    /// <remarks>
    /// It is still there when <see cref="WasReleased"/> is <see langword="true"/>, such as to know how strong a shot
    /// is.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public float HeldFor => Table.HeldFor(_slot, _action);

    /// <summary>
    /// Whether the action is down.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public bool IsDown => Table.IsDown(_slot, _action);

    /// <summary>
    /// The name of the action, such as "Jump".
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public string Name => Table.NameOf(_action);

    /// <summary>
    /// Whether the action just went down. It is <see langword="true"/> once for each press.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public bool WasPressed => Table.WasPressed(_slot, _action);

    /// <summary>
    /// Whether the action just went up. It is <see langword="true"/> once for each release.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public bool WasReleased => Table.WasReleased(_slot, _action);

    private InputActionTable Table => _table ?? throw new InvalidOperationException("This button is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");

    /// <summary>
    /// Changes the keys of the action, for every player, until the game closes.
    /// </summary>
    /// <param name="bindings">The new keys and buttons. Without any, nothing drives the action.</param>
    /// <exception cref="ArgumentException">One of them cannot be used for a button, such as a stick.</exception>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public void Rebind(params ReadOnlySpan<InputBinding> bindings) => Table.Rebind(_action, bindings);

    /// <summary>
    /// Gives the action back the keys that it had when the game started.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action does not come from <see cref="Game2D.Actions"/>.</exception>
    public void ResetBindings() => Table.ResetBindings(_action);

    /// <summary>
    /// Describes the action for the logs, such as <c>Jump: down</c>.
    /// </summary>
    /// <returns>The name of the action, and whether it is down.</returns>
    public override string ToString()
    {
        if (_table is null)
            return "InputButton, empty";

        return IsDown ? $"{Name}: down" : $"{Name}: up";
    }
}
