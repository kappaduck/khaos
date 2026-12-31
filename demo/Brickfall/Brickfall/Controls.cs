// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall;

[InputActions]
internal enum Controls
{
    [Axis(Scancode.Left, Scancode.Right)]
    [Axis(Scancode.A, Scancode.D)]
    [Axis(GamepadButton.DPadLeft, GamepadButton.DPadRight)]
    [Axis(GamepadAxis.LeftX)]
    Move,

    [Button(Scancode.Space, GamepadButton.South)]
    [Button(MouseButton.Left)]
    Launch
}
