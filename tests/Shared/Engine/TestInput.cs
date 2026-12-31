// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Input.Actions;
using System.Numerics;

namespace KappaDuck.Khaos.Testing.Engine;

internal sealed class TestInput
{
    internal const int Aim = 4;
    internal const int Fire = 1;
    internal const int Jump = 0;
    internal const int Move = 3;
    internal const int Turn = 2;

    private readonly InputDevices _devices;

    internal TestInput()
    {
        Table = new InputActionTable(
        [
            InputActionDefinition.Button("Jump", Scancode.Space, GamepadButton.South),
            InputActionDefinition.Button("Fire", MouseButton.Left),
            InputActionDefinition.Axis("Turn", InputBinding.Keys(Scancode.A, Scancode.D), GamepadAxis.LeftX),
            InputActionDefinition.Stick("Move", InputBinding.Keys(Scancode.A, Scancode.D, Scancode.W, Scancode.S), GamepadStick.Left),
            InputActionDefinition.Stick("Aim", GamepadStick.Right)
        ], Keyboard, Mouse, Gamepads);

        _devices = new InputDevices(Keyboard, Mouse, Gamepads, Table);
    }

    internal InputActions Everyone => Table.Everyone;

    internal GamepadSeats Gamepads { get; } = new();

    internal Keyboard Keyboard { get; } = new();

    internal Mouse Mouse { get; } = new();

    internal InputActionTable Table { get; }

    internal void BeginFrame(float seconds) => _devices.BeginFrame(seconds);

    internal void BeginStep(float seconds = 1f / 60) => _devices.BeginStep(seconds);

    internal void Connect(int seat) => Send(new Event(new GamepadConnected(seat)));

    internal void Disconnect(int seat) => Send(new Event(new GamepadDisconnected(seat)));

    internal void EndFrame() => _devices.EndFrame();

    internal void EndStep() => _devices.EndStep();

    internal void ForgetPresses() => _devices.ForgetPresses();

    internal void Push(int seat, GamepadAxis axis, float value) => Send(new Event(new GamepadAxisMoved(seat, axis, value)));

    internal void Press(Scancode key) => Send(new Event(new KeyPressed(key)));

    internal void Press(MouseButton button) => Send(new Event(new MouseButtonPressed(button, default, 1)));

    internal void Press(int seat, GamepadButton button) => Send(new Event(new GamepadButtonPressed(seat, button)));

    internal void Release(Scancode key) => Send(new Event(new KeyReleased(key)));

    internal void Release(MouseButton button) => Send(new Event(new MouseButtonReleased(button, default)));

    internal void Release(int seat, GamepadButton button) => Send(new Event(new GamepadButtonReleased(seat, button)));

    internal void Scroll(float notches) => Send(new Event(new MouseWheelScrolled(new Vector2(0f, notches), default)));

    internal void Send(in Event e) => _devices.Apply(in e);
}
