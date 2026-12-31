// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Frames.Input;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Input;

public class InputActionsBenchmarks
{
    private InputActions _actions = null!;

    [Params(false, true)]
    public bool Everyone { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        InputDevices devices = TestEngine.DevicesWith(new GamepadSeats(), ActionGame.Actions16());

        devices.Apply(new Event(new KeyPressed(Scancode.B)));
        devices.Apply(new Event(new GamepadAxisMoved(0, GamepadAxis.LeftX, 0.8f)));
        devices.Apply(new Event(new GamepadAxisMoved(0, GamepadAxis.LeftY, 0.4f)));

        _actions = Everyone ? devices.Actions : devices.Players[0].Actions;
    }

    [Benchmark]
    public float ReadAxis() => _actions.Axis(ActionGame.Steer).Value;

    [Benchmark]
    public bool ReadButton() => _actions.Button(1).WasPressed;

    [Benchmark]
    public Vector2 ReadStick() => _actions.Stick(ActionGame.Move).Value;

    [Benchmark]
    public InputStep ReadStickStep() => _actions.Stick(ActionGame.Move).Step;
}
