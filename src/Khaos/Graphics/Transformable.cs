// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// Something with a place on the screen, such as a sprite or a shape. It can move, turn and change size.
/// </summary>
/// <remarks>
/// Derive a class of your game from it to move several things as one, such as a tank with its turret.
/// </remarks>
public abstract class Transformable
{
    /// <summary>
    /// The point of the object that goes on <see cref="Position"/>, and that it turns and grows around. (0, 0) by
    /// default.
    /// </summary>
    public Point Origin
    {
        get;
        set => Change(ref field, value);
    }

    /// <summary>
    /// Where the object is, in units. (0, 0) by default.
    /// </summary>
    public Point Position
    {
        get;
        set => Change(ref field, value);
    }

    /// <summary>
    /// How much the object is turned around its <see cref="Origin"/>, clockwise.
    /// </summary>
    public Angle Rotation
    {
        get;
        set => Change(ref field, value);
    }

    /// <summary>
    /// How large the object is. At (2, 2) it is twice as large, and a negative number flips it. (1, 1) by default.
    /// </summary>
    public Vector2 Scale
    {
        get;
        set => Change(ref field, value);
    } = Vector2.One;

    /// <summary>
    /// The transform made of its <see cref="Origin"/>, its <see cref="Scale"/>, its <see cref="Rotation"/> and its
    /// <see cref="Position"/>.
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
