// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input;

/// <summary>
/// How the game reads the player, such as whether gamepads are on.
/// </summary>
public sealed class InputOptions
{
    internal const string Section = "input";

    /// <summary>
    /// Gets the options of the gamepads.
    /// </summary>
    public GamepadOptions Gamepads { get; } = new();

    internal IReadOnlyDictionary<string, string?[]>? ActionBindings { get; set; }
}
