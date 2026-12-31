// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// An input action that is held or not, such as jump: held, just pressed or just released, from any of its bindings.
/// </summary>
/// <remarks>
/// Read it from <see cref="Game2D.FixedUpdate"/>, <see cref="Game2D.Update"/> or <see cref="Game2D.Draw"/>, as the
/// keyboard. Two of its bindings held together count as one press.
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
    /// Gets the keys and buttons that drive the action, the ones it started with or the ones of <see cref="Rebind"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public ReadOnlySpan<InputBinding> Bindings => Table.BindingsOf(_action);

    /// <summary>
    /// Gets how long the action has been held, in seconds, still there when <see cref="WasReleased"/> is true and 0 after. It
    /// follows the clock of the game.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public float HeldFor => Table.HeldFor(_slot, _action);

    /// <summary>
    /// Gets a value indicating whether one of the bindings of the action is held right now.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public bool IsDown => Table.IsDown(_slot, _action);

    /// <summary>
    /// Gets the name of the action, such as "Jump", as the enum and the settings spell it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public string Name => Table.NameOf(_action);

    /// <summary>
    /// Gets a value indicating whether the action went down since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>. It is true once per press, even when the action is already up again.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public bool WasPressed => Table.WasPressed(_slot, _action);

    /// <summary>
    /// Gets a value indicating whether the action went up since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>. It goes up once none of its bindings is held.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public bool WasReleased => Table.WasReleased(_slot, _action);

    private InputActionTable Table => _table ?? throw new InvalidOperationException("This button is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");

    /// <summary>
    /// Replaces the keys and buttons of the action, for every player, until the game closes.
    /// </summary>
    /// <param name="bindings">The new bindings: keys, buttons of the mouse or of a gamepad. None leaves the action unbound.</param>
    /// <exception cref="ArgumentException">A binding is an axis, a stick, or a few keys read as a direction.</exception>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public void Rebind(params ReadOnlySpan<InputBinding> bindings) => Table.Rebind(_action, bindings);

    /// <summary>
    /// Gives the action back the bindings the game started with, the ones of its enum or of the settings.
    /// </summary>
    /// <exception cref="InvalidOperationException">The action is empty: it was never read from <c>Actions</c>.</exception>
    public void ResetBindings() => Table.ResetBindings(_action);

    /// <summary>
    /// Describes the action for the debugger and the logs, such as <c>Jump: down</c>.
    /// </summary>
    /// <returns>The name of the action and whether it is held.</returns>
    public override string ToString()
    {
        if (_table is null)
            return "InputButton, empty";

        return IsDown ? $"{Name}: down" : $"{Name}: up";
    }
}
