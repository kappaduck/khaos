// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Input;

internal sealed class InputDevices(Keyboard keyboard, Mouse mouse)
{
    internal void Apply(in Event e)
    {
        keyboard.Apply(in e);
        mouse.Apply(in e);
    }

    internal void Attach(Window window) => mouse.Attach(window);

    internal void BeginStep()
    {
        keyboard.BeginStep();
        mouse.BeginStep();
    }

    internal void EndFrame()
    {
        keyboard.EndFrame();
        mouse.EndFrame();
    }

    internal void EndStep()
    {
        keyboard.EndStep();
        mouse.EndStep();
    }

    internal void GiveTo(Game2D game)
    {
        game.Keyboard = keyboard;
        game.Mouse = mouse;
    }

    internal bool Ignores(in Event e) => e.TryGetValue(out MouseButtonReleased released) && !mouse.IsDown(released.Button);

    internal void ForgetPresses()
    {
        keyboard.ForgetPresses();
        mouse.ForgetPresses();
    }

    internal bool TryReleaseAMouseButton(out Event released)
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
