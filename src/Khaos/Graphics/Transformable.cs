// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// The base of the objects that have a place on the screen: a position, a rotation and a scale.
/// </summary>
/// <remarks>
/// Derive a class of your game from it to give it the same place as a sprite, such as a group drawn as one.
/// </remarks>
public abstract class Transformable
{
    /// <summary>
    /// Gets or sets the point of the object that sits on <see cref="Position"/>, and that it turns and scales around.
    /// It is counted from the object's own corner or center, in units. (0, 0) by default.
    /// </summary>
    public Point Origin
    {
        get;
        set => Change(ref field, value);
    }

    /// <summary>
    /// Gets or sets where the object is on the screen, in units. (0, 0) by default.
    /// </summary>
    public Point Position
    {
        get;
        set => Change(ref field, value);
    }

    /// <summary>
    /// Gets or sets how much the object is turned around its <see cref="Origin"/>, clockwise on the screen.
    /// </summary>
    public Angle Rotation
    {
        get;
        set => Change(ref field, value);
    }

    /// <summary>
    /// Gets or sets how much the object is stretched on each axis. (1, 1) by default, its real size.
    /// </summary>
    public Vector2 Scale
    {
        get;
        set => Change(ref field, value);
    } = Vector2.One;

    /// <summary>
    /// Gets the transform from the object's own coordinates to the screen, made of its <see cref="Origin"/>,
    /// <see cref="Scale"/>, <see cref="Rotation"/> and <see cref="Position"/>.
    /// </summary>
    public Transform Transform => Transform.Create(Position, Rotation, Scale, Origin);

    private protected bool HasChanged { get; set; } = true;

    private protected void Change<T>(ref T current, T value) where T : IEquatable<T>
    {
        if (current.Equals(value))
            return;

        current = value;
        HasChanged = true;
    }
}
