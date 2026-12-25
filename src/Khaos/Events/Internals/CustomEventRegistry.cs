// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Events.Internals;

internal static class CustomEventRegistry
{
    internal const int MaxCapacity = 1 << 16;

    private static readonly Lock _lock = new();

    private static (SDL_EventType Type, ICustomEventSlots Slots)[] _slots = [];

    internal static string? Describe(SDL_EventType type, int code) => Find(type)?.Describe(code);

    internal static CustomEventSlots<T> Register<T>(int capacity, bool explicitly) where T : struct
    {
        lock (_lock)
        {
            if (CustomEventSlots<T>.Registered is { } existing)
            {
                if (explicitly && existing.Capacity != capacity)
                    throw new InvalidOperationException($"{typeof(T).Name} already has {existing.Capacity} slots. Register it once, before its first push.");

                return existing;
            }

            uint type = SDL3.RegisterEvents(1);

            if (type == 0)
                throw new InvalidOperationException("Every type of custom event is taken. A game sends at most 32767 types of its own events.");

            CustomEventSlots<T> slots = new((SDL_EventType)type, capacity);

            _slots = [.. _slots, (slots.Type, slots)];
            CustomEventSlots<T>.Registered = slots;

            return slots;
        }
    }

    internal static void Release(SDL_EventType type, int code) => Find(type)?.Release(code);

    internal static void ReleaseAll()
    {
        foreach ((_, ICustomEventSlots slots) in _slots)
            slots.ReleaseAll();
    }

    private static ICustomEventSlots? Find(SDL_EventType type)
    {
        foreach ((SDL_EventType owned, ICustomEventSlots slots) in _slots)
        {
            if (owned == type)
                return slots;
        }

        return null;
    }
}
