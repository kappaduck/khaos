// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Benchmarks.Frames.Input;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using ClickButton = KappaDuck.Khaos.Input.MouseButton;
using PadButton = KappaDuck.Khaos.Input.GamepadButton;

namespace KappaDuck.Khaos.Benchmarks.Micro.Hosting.Engine;

public class ReceivedEventBenchmarks
{
    private const int EventsPerCall = 2;
    private const short FarLeft = -30_000;
    private const short FarRight = 30_000;

    private VirtualGamepad _gamepad = null!;
    private RunningLoop _loop = null!;

    private SDL_Event _buttonDown;
    private SDL_Event _buttonUp;
    private SDL_Event _keyDown;
    private SDL_Event _keyUp;
    private SDL_Event _mouseDown;
    private SDL_Event _mouseMoved;
    private SDL_Event _mouseUp;
    private SDL_Event _resized;
    private SDL_Event _stickLeft;
    private SDL_Event _stickRight;
    private SDL_Event _wheelTurned;

    [GlobalSetup]
    public void StartEngine()
    {
        ActionGame game = new();

        _loop = Headless.Start(game, TimeProvider.System, ActionGame.Actions16());
        _gamepad = VirtualGamepad.AttachTo(_loop);

        uint window = SDLVideo.IdOf(game.Window);

        _buttonDown = new SDL_Event(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonDown, _gamepad.Id, (byte)PadButton.South));
        _buttonUp = new SDL_Event(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonUp, _gamepad.Id, (byte)PadButton.South));
        _keyDown = new SDL_Event(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.B, 0));
        _keyUp = new SDL_Event(new SDL_KeyboardEvent(SDL_EventType.KeyUp, (int)Scancode.B, 0));
        _mouseDown = new SDL_Event(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonDown, window, (byte)ClickButton.Left, 1, 8f, 8f));
        _mouseMoved = new SDL_Event(new SDL_MouseMotionEvent(window, 8f, 8f, 1f, 1f));
        _mouseUp = new SDL_Event(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonUp, window, (byte)ClickButton.Left, 1, 8f, 8f));
        _resized = new SDL_Event(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720));
        _stickLeft = new SDL_Event(new SDL_GamepadAxisEvent(_gamepad.Id, (byte)GamepadAxis.LeftX, FarLeft));
        _stickRight = new SDL_Event(new SDL_GamepadAxisEvent(_gamepad.Id, (byte)GamepadAxis.LeftX, FarRight));
        _wheelTurned = new SDL_Event(new SDL_MouseWheelEvent(window, 0f, 1f, 8f, 8f));
    }

    [GlobalCleanup]
    public void StopEngine()
    {
        _gamepad.Dispose();
        _loop.Dispose();
    }

    [Benchmark(OperationsPerInvoke = EventsPerCall)]
    public void GamepadButton() => Receive(in _buttonDown, in _buttonUp);

    [Benchmark(OperationsPerInvoke = EventsPerCall)]
    public void GamepadStick() => Receive(in _stickLeft, in _stickRight);

    [Benchmark(OperationsPerInvoke = EventsPerCall)]
    public void Key() => Receive(in _keyDown, in _keyUp);

    [Benchmark(OperationsPerInvoke = EventsPerCall)]
    public void MouseButton() => Receive(in _mouseDown, in _mouseUp);

    [Benchmark]
    public void MouseMotion() => _loop.Receive(in _mouseMoved);

    [Benchmark]
    public void MouseWheel() => _loop.Receive(in _wheelTurned);

    [Benchmark]
    public void WindowResize() => _loop.Receive(in _resized);

    private void Receive(in SDL_Event first, in SDL_Event second)
    {
        _loop.Receive(in first);
        _loop.Receive(in second);
    }
}
