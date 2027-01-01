// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// A corner of a triangle, with its own color.
/// </summary>
/// <param name="Position">Where the corner is, in units.</param>
/// <param name="Color">The color of the corner. It changes little by little to the ones of the other corners.</param>
public readonly record struct Vertex(Point Position, Color Color)
{
    /// <summary>
    /// Creates a corner that shows a place of an image.
    /// </summary>
    /// <param name="position">Where the corner is, in units.</param>
    /// <param name="color">The color to tint the image with. White leaves it as it is.</param>
    /// <param name="textureCoordinates">Where the corner is in the image, in pixels of the image.</param>
    public Vertex(Point position, Color color, Point textureCoordinates) : this(position, color) => TextureCoordinates = textureCoordinates;

    /// <summary>
    /// Where the corner is in the image, in pixels of the image. (0, 0) by default.
    /// </summary>
    public Point TextureCoordinates { get; init; }
}
