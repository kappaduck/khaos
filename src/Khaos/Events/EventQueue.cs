// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// Sends events of your own to <see cref="Game2D.OnEvent"/>, such as the end of a level. Any thread can use it, and
/// each event arrives as a <see cref="CustomEvent"/>.
/// </summary>
public static class EventQueue
{
    /// <summary>
    /// Sets how many events of one type can wait at once. It is 16 without this call.
    /// </summary>
    /// <remarks>
    /// Call it before the first event of this type is sent.
    /// </remarks>
    /// <typeparam name="T">The type of the events.</typeparam>
    /// <param name="capacity">How many events can wait, from 1 to 65536.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1 or above 65536.</exception>
    /// <exception cref="InvalidOperationException"><typeparamref name="T"/> already has another capacity, or the game has too many types of events.</exception>
    public static void Register<T>(int capacity) where T : struct
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(capacity, CustomEventRegistry.MaxCapacity);

        _ = CustomEventRegistry.Register<T>(capacity, true);
    }

    /// <summary>
    /// Sends an event of your own to <see cref="Game2D.OnEvent"/>.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="payload">The event to send.</param>
    /// <returns>
    /// <see langword="true"/> when the event is on its way. <see langword="false"/> when too many events of this type
    /// are already waiting, or when the game is not running.
    /// </returns>
    /// <exception cref="InvalidOperationException">The game has too many types of events.</exception>
    public static bool TryPush<T>(T payload) where T : struct
    {
        CustomEventSlots<T> slots = CustomEventSlots<T>.GetOrRegister();

        if (!slots.TryAdd(in payload, out int code))
            return false;

        SDL_Event native = new(new SDL_UserEvent(slots.Type, code));

        if (SDL3.PushEvent(ref native))
            return true;

        slots.Release(code);
        return false;
    }
}
