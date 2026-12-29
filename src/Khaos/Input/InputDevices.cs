// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Input;

internal sealed class InputDevices(Keyboard keyboard, Mouse mouse, GamepadSeats gamepads)
{
    internal Keyboard Keyboard => keyboard;

    internal GamepadSeats Gamepads => gamepads;

    internal Mouse Mouse => mouse;

    internal void AdvanceRumble(float seconds) => gamepads.AdvanceRumble(seconds);

    internal void Apply(in Event e)
    {
        keyboard.Apply(in e);
        mouse.Apply(in e);
        gamepads.Apply(in e);
    }

    internal void Attach(Window window, InputOptions options, ILoggerFactory loggers)
    {
        mouse.Attach(window);
        gamepads.Configure(options.Gamepads, loggers.CreateLogger<GamepadSeats>());
    }

    internal void BeginStep()
    {
        keyboard.BeginStep();
        mouse.BeginStep();
        gamepads.BeginStep();
    }

    internal void Detach() => gamepads.DetachAll();

    internal void EndFrame()
    {
        keyboard.EndFrame();
        mouse.EndFrame();
        gamepads.EndFrame();
    }

    internal void EndStep()
    {
        keyboard.EndStep();
        mouse.EndStep();
        gamepads.EndStep();
    }

    internal bool Ignores(in Event e) => e.TryGetValue(out MouseButtonReleased released) && !mouse.IsDown(released.Button);

    internal void ForgetPresses()
    {
        keyboard.ForgetPresses();
        mouse.ForgetPresses();
        gamepads.ForgetPresses();
    }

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
