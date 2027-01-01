// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;
using System.ComponentModel;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// One action of a game. Khaos writes it from the enum marked <see cref="InputActionsAttribute"/>, so you never use it
/// yourself.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct InputActionDefinition
{
    private InputActionDefinition(string name, InputActionKind kind, ReadOnlySpan<InputBinding> bindings)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        InputBinding.ThrowUnlessTheyFit(kind, bindings);

        Name = name;
        Kind = kind;
        Bindings = bindings.ToArray();
    }

    internal InputBinding[] Bindings { get; }

    internal InputActionKind Kind { get; }

    internal string Name { get; }

    /// <summary>
    /// Creates an action that goes from -1 to 1.
    /// </summary>
    /// <param name="name">The name of the action, as the settings write it.</param>
    /// <param name="bindings">The keys and the buttons that it starts with.</param>
    /// <returns>The action.</returns>
    /// <exception cref="ArgumentException">The name is empty, or one of the bindings cannot be used for an axis.</exception>
    public static InputActionDefinition Axis(string name, params ReadOnlySpan<InputBinding> bindings) => new(name, InputActionKind.Axis, bindings);

    /// <summary>
    /// Creates an action that is down or up.
    /// </summary>
    /// <param name="name">The name of the action, as the settings write it.</param>
    /// <param name="bindings">The keys and the buttons that it starts with.</param>
    /// <returns>The action.</returns>
    /// <exception cref="ArgumentException">The name is empty, or one of the bindings cannot be used for a button.</exception>
    public static InputActionDefinition Button(string name, params ReadOnlySpan<InputBinding> bindings) => new(name, InputActionKind.Button, bindings);

    /// <summary>
    /// Creates an action that is a direction.
    /// </summary>
    /// <param name="name">The name of the action, as the settings write it.</param>
    /// <param name="bindings">The keys and the buttons that it starts with.</param>
    /// <returns>The action.</returns>
    /// <exception cref="ArgumentException">The name is empty, or one of the bindings cannot be used for a stick.</exception>
    public static InputActionDefinition Stick(string name, params ReadOnlySpan<InputBinding> bindings) => new(name, InputActionKind.Stick, bindings);
}
