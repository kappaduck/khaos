// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// A shape that your game keeps and draws, a <see cref="RectangleShape"/>, a <see cref="CircleShape"/> or a
/// <see cref="PolygonShape"/>.
/// </summary>
/// <remarks>
/// It has a color or an image inside, and an outline when you want one.
/// </remarks>
public abstract class Shape : Transformable, IDrawable
{
    private readonly TriangleBuffer _triangles = new();

    private float _builtForPixelsPerUnit;
    private int _fillIndices;
    private bool _mustBuild = true;
    private int _textureVersion;

    private protected Shape()
    {
    }

    /// <summary>
    /// The color inside of the shape. White by default.
    /// </summary>
    public Color FillColor
    {
        get;
        set => Reshape(ref field, value);
    } = Color.White;

    /// <summary>
    /// The color of the outline. Black by default.
    /// </summary>
    public Color OutlineColor
    {
        get;
        set => Reshape(ref field, value);
    } = Color.Black;

    /// <summary>
    /// How thick the outline is, in units. 0 by default, which draws none.
    /// </summary>
    public float OutlineThickness
    {
        get;
        set => Reshape(ref field, value);
    }

    /// <summary>
    /// The part of the <see cref="Texture"/> to show, in pixels of the image. <see langword="null"/> by default, for
    /// the whole image.
    /// </summary>
    public RectI? Region
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            Reshape();
        }
    }

    /// <summary>
    /// The image inside of the shape, stretched to its size. <see langword="null"/> by default.
    /// </summary>
    /// <remarks>
    /// <see cref="FillColor"/> tints the image, and white leaves it as it is. The outline goes over it.
    /// </remarks>
    public Texture? Texture
    {
        get;
        set
        {
            if (ReferenceEquals(field, value))
                return;

            field = value;
            Reshape();
        }
    }

    private protected abstract Rect Bounds { get; }

    private protected float Outline => OutlineThickness > 0f ? OutlineThickness : 0f;

    /// <summary>
    /// Draws the shape.
    /// </summary>
    /// <param name="canvas">What to draw on.</param>
    /// <exception cref="ArgumentNullException"><paramref name="canvas"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics card could not draw it.</exception>
    public void Draw(Canvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);

        float pixelsPerUnit = canvas.PixelsPerUnit * MathF.Max(MathF.Abs(Scale.X), MathF.Abs(Scale.Y));

        if (_mustBuild || pixelsPerUnit != _builtForPixelsPerUnit || (Texture is not null && Texture.Version != _textureVersion))
            Rebuild(pixelsPerUnit);

        if (HasChanged)
            ApplyTransform();

        if (Texture is null)
        {
            canvas.DrawTriangles(_triangles.Transformed, _triangles.Indices);
            return;
        }

        if (Region is not { IsEmpty: true })
            canvas.DrawTriangles(Texture, _triangles.Transformed, _triangles.Indices[.._fillIndices]);

        canvas.DrawTriangles(_triangles.Transformed, _triangles.Indices[_fillIndices..]);
    }

    private protected abstract void BuildFill(TriangleBuffer triangles, float pixelsPerUnit);

    private protected abstract void BuildOutline(TriangleBuffer triangles, float pixelsPerUnit);

    private protected void Reshape<T>(ref T current, T value) where T : IEquatable<T>
    {
        if (current.Equals(value))
            return;

        current = value;
        Reshape();
    }

    private protected void Reshape() => _mustBuild = true;

    private void Rebuild(float pixelsPerUnit)
    {
        _triangles.Clear();

        BuildFill(_triangles, pixelsPerUnit);
        _fillIndices = _triangles.Indices.Length;

        if (Texture is not null)
            _triangles.StretchImage(Bounds, ShapeGeometry.TextureCoordinates(Region ?? new RectI(PointI.Zero, Texture.Size), Texture.Size));

        if (Outline > 0f)
            BuildOutline(_triangles, pixelsPerUnit);

        _builtForPixelsPerUnit = pixelsPerUnit;
        _textureVersion = Texture?.Version ?? 0;
        _mustBuild = false;
        HasChanged = true;
    }

    private void ApplyTransform()
    {
        _triangles.Transform(Transform.Matrix);
        HasChanged = false;
    }
}
