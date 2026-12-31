// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;
using System.ComponentModel;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// An input action as the game declares it: its name, its kind and the bindings it starts with. Khaos writes these
/// from an enum marked <see cref="InputActionsAttribute"/>; a game does not use them directly.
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
    /// Declares an action that reads from -1 to 1, such as steering.
    /// </summary>
    /// <param name="name">The name of the action, as the settings spell it.</param>
    /// <param name="bindings">The bindings the action starts with.</param>
    /// <returns>The declared action.</returns>
    /// <exception cref="ArgumentException">The name is empty, or a binding cannot drive an axis.</exception>
    public static InputActionDefinition Axis(string name, params ReadOnlySpan<InputBinding> bindings) => new(name, InputActionKind.Axis, bindings);

    /// <summary>
    /// Declares an action that is held or not, such as jumping.
    /// </summary>
    /// <param name="name">The name of the action, as the settings spell it.</param>
    /// <param name="bindings">The bindings the action starts with.</param>
    /// <returns>The declared action.</returns>
    /// <exception cref="ArgumentException">The name is empty, or a binding cannot drive a button.</exception>
    public static InputActionDefinition Button(string name, params ReadOnlySpan<InputBinding> bindings) => new(name, InputActionKind.Button, bindings);

    /// <summary>
    /// Declares an action that reads a direction, such as moving.
    /// </summary>
    /// <param name="name">The name of the action, as the settings spell it.</param>
    /// <param name="bindings">The bindings the action starts with.</param>
    /// <returns>The declared action.</returns>
    /// <exception cref="ArgumentException">The name is empty, or a binding cannot drive a stick.</exception>
    public static InputActionDefinition Stick(string name, params ReadOnlySpan<InputBinding> bindings) => new(name, InputActionKind.Stick, bindings);
}
