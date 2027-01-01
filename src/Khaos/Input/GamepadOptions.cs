// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Gamepads;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// How the game reads the gamepads.
/// </summary>
public sealed class GamepadOptions
{
    /// <summary>
    /// How far a stick must move before it counts, from 0 to 0.95. 0.15 by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>input:gamepads:deadZone</c>. While the game runs, <see cref="Gamepad.DeadZone"/>
    /// changes it for one gamepad.
    /// </remarks>
    public float DeadZone { get; set; } = RadialDeadZone.Default;

    /// <summary>
    /// Whether the game reads gamepads. <see langword="true"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>input:gamepads:enabled</c>.
    /// </remarks>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// The path of a file that describes gamepads that Khaos does not know. <see langword="null"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>input:gamepads:mappingsPath</c>. The path starts from the folder of the game.
    /// </remarks>
    public string? MappingsPath { get; set; }

    /// <summary>
    /// How strong the gamepads shake, from 0, which is not at all, to 1, the default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>input:gamepads:rumbleStrength</c>. While the game runs,
    /// <see cref="Gamepad.RumbleStrength"/> changes it for one gamepad.
    /// </remarks>
    public float RumbleStrength { get; set; } = 1f;
}
