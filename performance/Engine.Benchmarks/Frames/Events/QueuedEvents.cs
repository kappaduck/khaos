// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Benchmarks.Frames.Events;

internal static class QueuedEvents
{
    internal static void Push(int count, int frame)
    {
        if (count == 0)
            return;

        Push(new SDL_Event(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720)));
        _ = EventQueue.TryPush(new ScoreChanged(frame));

        for (int i = 2; i < count; i++)
        {
            SDL_EventType type = i % 2 == 0 ? SDL_EventType.KeyDown : SDL_EventType.KeyUp;
            Push(new SDL_Event(new SDL_KeyboardEvent(type, (int)Scancode.Space, 0)));
        }
    }

    private static void Push(SDL_Event e)
    {
        if (!SDL3.PushEvent(ref e))
            throw new InvalidOperationException("SDL_PushEvent refused the event.");
    }
}
