// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input.Actions;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Input;

internal sealed class InputDevices(Keyboard keyboard, Mouse mouse, GamepadSeats gamepads, InputActionTable actions)
{
    internal InputActions Actions => actions.Everyone;

    internal GamepadSeats Gamepads => gamepads;

    internal Keyboard Keyboard => keyboard;

    internal Mouse Mouse => mouse;

    internal ReadOnlySpan<PlayerInput> Players => actions.Players;

    internal void AdvanceRumble(float seconds) => gamepads.AdvanceRumble(seconds);

    internal void Apply(in Event e)
    {
        keyboard.Apply(in e);
        mouse.Apply(in e);
        gamepads.Apply(in e);
        actions.Apply(in e);
    }

    internal void Attach(Window window, InputOptions options, ILoggerFactory loggers)
    {
        mouse.Attach(window);
        gamepads.Configure(options.Gamepads, loggers.CreateLogger<GamepadSeats>());

        if (options.ActionBindings is { } settings)
            ConfiguredBindings.Apply(settings, actions, loggers.CreateLogger<InputActions>());
    }

    internal void BeginFrame(float seconds) => actions.BeginFrame(seconds);

    internal void BeginStep(float seconds)
    {
        keyboard.BeginStep();
        mouse.BeginStep();
        gamepads.BeginStep();
        actions.BeginStep(seconds);
    }

    internal void Detach() => gamepads.DetachAll();

    internal void EndFrame()
    {
        keyboard.EndFrame();
        mouse.EndFrame();
        gamepads.EndFrame();
        actions.EndFrame();
    }

    internal void EndStep()
    {
        keyboard.EndStep();
        mouse.EndStep();
        gamepads.EndStep();
        actions.EndStep();
    }

    internal void ForgetPresses()
    {
        keyboard.ForgetPresses();
        mouse.ForgetPresses();
        gamepads.ForgetPresses();
        actions.ForgetPresses();
    }

    internal bool Ignores(in Event e) => e.TryGetValue(out MouseButtonReleased released) && !mouse.IsDown(released.Button);

    internal void PauseRumble() => gamepads.PauseRumble();

    internal void Release(int seat) => gamepads.Release(seat);

    internal bool TryReleaseMouseButton(out Event released)
    {
        if (!mouse.TryGetHeldButton(out MouseButton button))
        {
            released = default;
            return false;
        }

        released = new Event(new MouseButtonReleased(button, mouse.Position));
        return true;
    }
}
