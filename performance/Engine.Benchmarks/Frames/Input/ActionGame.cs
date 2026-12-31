// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Input;

internal sealed class ActionGame() : Game2D("Benchmarks", 1280, 720)
{
    internal const int Buttons = 14;
    internal const int Steer = Buttons;
    internal const int Move = Buttons + 1;

    internal int Pressed { get; private set; }

    internal Vector2 Position { get; private set; }

    internal static InputActionDefinition[] Actions16()
    {
        InputActionDefinition[] definitions = new InputActionDefinition[Buttons + 2];

        for (int i = 0; i < Buttons; i++)
            definitions[i] = InputActionDefinition.Button($"Button{i}", (Scancode)((int)Scancode.A + i), (GamepadButton)(i % 11));

        definitions[Steer] = InputActionDefinition.Axis("Steer", InputBinding.Keys(Scancode.Left, Scancode.Right), GamepadAxis.LeftX);
        definitions[Move] = InputActionDefinition.Stick("Move", InputBinding.Keys(Scancode.A, Scancode.D, Scancode.W, Scancode.S), GamepadStick.Left);

        return definitions;
    }

    protected internal override void Draw(Canvas canvas, Frame frame)
    {
    }

    protected internal override void FixedUpdate(GameTime time)
    {
        for (int i = 0; i < Buttons; i++)
        {
            if (Actions.Button(i).WasPressed)
                Pressed++;
        }

        Position += (Actions.Stick(Move).Value + new Vector2(Actions.Axis(Steer).Value, 0f)) * time.Delta;
    }
}
