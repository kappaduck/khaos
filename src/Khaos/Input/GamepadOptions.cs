// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Gamepads;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Whether the game reads gamepads, the dead zone of their sticks, the strength of their rumble, and extra mappings.
/// </summary>
public sealed class GamepadOptions
{
    /// <summary>
    /// Gets or sets how far a stick must move from its center before it counts, from 0 to 0.95. 0.15 by default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>input:gamepads:deadZone</c>. A game can change it for one gamepad while it runs,
    /// with <see cref="Gamepad.DeadZone"/>.
    /// </remarks>
    public float DeadZone { get; set; } = RadialDeadZone.Default;

    /// <summary>
    /// Gets or sets whether the game reads gamepads. <see langword="true"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>input:gamepads:enabled</c>.
    /// </remarks>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the path of a file of gamepad mappings, for gamepads Khaos does not know. None by default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>input:gamepads:mappingsPath</c>. A relative path starts from the folder of the game.
    /// </remarks>
    public string? MappingsPath { get; set; }

    /// <summary>
    /// Gets or sets how strong every rumble is, from 0, which is none, to 1, the default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>input:gamepads:rumbleStrength</c>. A game can change it for one gamepad while it runs,
    /// with <see cref="Gamepad.RumbleStrength"/>.
    /// </remarks>
    public float RumbleStrength { get; set; } = 1f;
}
