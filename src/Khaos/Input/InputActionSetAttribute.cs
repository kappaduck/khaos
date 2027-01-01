// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.ComponentModel;
using System.Reflection;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Holds the actions of a game. Khaos writes it from the enum marked <see cref="InputActionsAttribute"/>, so you never
/// use it yourself.
/// </summary>
[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public abstract class InputActionSetAttribute : Attribute
{
    /// <summary>
    /// Creates the actions of the game.
    /// </summary>
    /// <returns>The actions, in the order of the enum.</returns>
    public abstract InputActionDefinition[] CreateActions();

    internal static InputActionDefinition[] Find(Assembly assembly)
    {
        Attribute[] sets = GetCustomAttributes(assembly, typeof(InputActionSetAttribute));

        return sets.Length switch
        {
            0 => [],
            1 => ((InputActionSetAttribute)sets[0]).CreateActions(),
            _ => throw new InvalidOperationException("The assembly of the game holds two sets of input actions. A game declares its input actions on one enum marked [InputActions].")
        };
    }
}
