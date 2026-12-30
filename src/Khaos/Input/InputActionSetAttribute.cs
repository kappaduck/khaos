// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.ComponentModel;
using System.Reflection;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Gives Khaos the input actions of a game. Khaos writes one for the enum marked <see cref="InputActionsAttribute"/>
/// and puts it on the assembly of the game; a game does not use it directly.
/// </summary>
[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public abstract class InputActionSetAttribute : Attribute
{
    /// <summary>
    /// Makes the input actions of the game, in the order of their enum.
    /// </summary>
    /// <returns>The actions of the game.</returns>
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
