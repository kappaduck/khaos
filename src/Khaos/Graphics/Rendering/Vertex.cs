// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics.Rendering;

/// <summary>
/// A corner of a triangle, with its own color.
/// </summary>
/// <param name="Position">Where the corner is, in units.</param>
/// <param name="Color">The color of the corner. Between two corners, one color turns into the other.</param>
public readonly record struct Vertex(Point Position, Color Color)
{
    /// <summary>
    /// Creates a corner that takes a place in an image.
    /// </summary>
    /// <param name="position">Where the corner is, in units.</param>
    /// <param name="color">The color the image is multiplied by. White leaves it as it is.</param>
    /// <param name="textureCoordinates">The place in the image, in pixels of the image.</param>
    public Vertex(Point position, Color color, Point textureCoordinates) : this(position, color) => TextureCoordinates = textureCoordinates;

    /// <summary>
    /// Gets the place of the corner in the image, in pixels of the image. (0, 0) by default, its top-left corner.
    /// </summary>
    public Point TextureCoordinates { get; init; }
}
