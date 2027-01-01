// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// An image that your game keeps and draws. It can move, turn, change size and change color.
/// </summary>
/// <remarks>
/// Its <see cref="Transformable.Position"/> is where its top-left corner goes, unless you change its
/// <see cref="Transformable.Origin"/>. Several sprites can share one <see cref="Graphics.Texture"/>.
/// </remarks>
public sealed class Sprite : Transformable, IDrawable
{
    private readonly TriangleBuffer _triangles = new();

    private int _textureVersion;

    /// <summary>
    /// Creates a sprite from a whole image.
    /// </summary>
    /// <param name="texture">The image to show.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    public Sprite(Texture texture)
    {
        ArgumentNullException.ThrowIfNull(texture);
        Texture = texture;
    }

    /// <summary>
    /// Creates a sprite from a part of an image, such as one picture of a sprite sheet.
    /// </summary>
    /// <param name="texture">The image to show.</param>
    /// <param name="region">The part of the image to show, in pixels of the image.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    public Sprite(Texture texture, RectI region)
    {
        ArgumentNullException.ThrowIfNull(texture);

        Texture = texture;
        Region = region;
    }

    /// <summary>
    /// Creates a sprite from a whole image, at this place.
    /// </summary>
    /// <param name="texture">The image to show.</param>
    /// <param name="position">Where the top-left corner of the sprite goes, in units.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    public Sprite(Texture texture, Point position) : this(texture) => Position = position;

    /// <summary>
    /// Creates a sprite from a part of an image, at this place.
    /// </summary>
    /// <param name="texture">The image to show.</param>
    /// <param name="position">Where the top-left corner of the sprite goes, in units.</param>
    /// <param name="region">The part of the image to show, in pixels of the image.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    public Sprite(Texture texture, Point position, RectI region) : this(texture, region) => Position = position;

    /// <summary>
    /// The color to tint the image with. White by default, which leaves it as it is. With a lower alpha, the sprite
    /// fades.
    /// </summary>
    public Color Color
    {
        get;
        set => Change(ref field, value);
    } = Color.White;

    /// <summary>
    /// The part of the image to show, in pixels of the image. <see langword="null"/> by default, for the whole image.
    /// </summary>
    /// <remarks>
    /// The size of this part is the size of the sprite, in units.
    /// </remarks>
    public RectI? Region
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            HasChanged = true;
        }
    }

    /// <summary>
    /// The image to show. The <see cref="Region"/> stays the same with a new image.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public Texture Texture
    {
        get;
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            if (ReferenceEquals(field, value))
                return;

            field = value;
            HasChanged = true;
        }
    }

    /// <summary>
    /// Draws the sprite.
    /// </summary>
    /// <param name="canvas">What to draw on.</param>
    /// <exception cref="ArgumentNullException"><paramref name="canvas"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics card could not draw it.</exception>
    public void Draw(Canvas canvas)
    {
        ArgumentNullException.ThrowIfNull(canvas);

        if (HasChanged || Texture.Version != _textureVersion)
            Rebuild();

        canvas.DrawTriangles(Texture, _triangles.Transformed, _triangles.Indices);
    }

    private void Rebuild()
    {
        RectI region = Region ?? new RectI(PointI.Zero, Texture.Size);

        _triangles.Clear();

        if (!region.IsEmpty)
        {
            Rect bounds = new(Point.Zero, region.Size);

            _triangles.AddImage(bounds, ShapeGeometry.TextureCoordinates(region, Texture.Size), new SDL_FColor(Color));
            _triangles.Transform(Transform.Matrix);
        }

        _textureVersion = Texture.Version;
        HasChanged = false;
    }
}
