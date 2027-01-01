// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// Groups the events of your game, so that <see cref="Game2D.OnEvent"/> can match them by name on a
/// <see cref="CustomEvent"/>.
/// </summary>
/// <remarks>
/// Put it on a <see langword="readonly partial struct"/>. Each of the events is a
/// <see langword="readonly record struct"/>.
/// </remarks>
/// <param name="events">The events of the group, such as <c>typeof(LevelCompleted)</c>.</param>
[AttributeUsage(AttributeTargets.Struct, Inherited = false)]
[Conditional("KHAOS_CUSTOM_EVENTS_METADATA")]
public sealed class CustomEventsAttribute(params Type[] events) : Attribute
{
    /// <summary>
    /// The events of the group.
    /// </summary>
    public IReadOnlyList<Type> Events { get; } = events;
}
