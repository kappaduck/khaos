// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// An event of your own, sent with <see cref="EventQueue.TryPush{T}(T)"/>.
/// </summary>
/// <remarks>
/// Read its value with <see cref="TryGet{T}(out T)"/> during <see cref="Game2D.OnEvent"/>, since it is gone after.
/// </remarks>
[KhaosEvent(SDL_EventType.User, SDL_EventType.Last)]
public readonly record struct CustomEvent
{
    internal CustomEvent(in SDL_UserEvent native)
    {
        Code = native.Code;
        Type = native.Type;
    }

    internal int Code { get; }

    internal SDL_EventType Type { get; }

    /// <summary>
    /// Checks whether the event carries a <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <returns><see langword="true"/> when it carries a <typeparamref name="T"/>.</returns>
    public bool Is<T>() where T : struct => CustomEventSlots<T>.TryGetOwner(Type, out _);

    /// <summary>
    /// Describes the value for the logs, such as <c>LevelFinished { Level = 3 }</c>.
    /// </summary>
    /// <returns>The text of the value, or <c>CustomEvent { }</c> once <see cref="Game2D.OnEvent"/> is over.</returns>
    public override string ToString() => CustomEventRegistry.Describe(Type, Code) ?? "CustomEvent { }";

    /// <summary>
    /// Reads the value of the event when it is a <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value, or the default one when the event carries something else.</param>
    /// <returns><see langword="true"/> when it carries a <typeparamref name="T"/>.</returns>
    public bool TryGet<T>(out T value) where T : struct
    {
        if (CustomEventSlots<T>.TryGetOwner(Type, out CustomEventSlots<T>? slots))
            return slots.TryRead(Code, out value);

        value = default;
        return false;
    }

    internal void Release() => CustomEventRegistry.Release(Type, Code);
}
