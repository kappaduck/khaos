// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// An image your game keeps and draws, whole or in part, that can move, turn, scale and change color.
/// </summary>
/// <remarks>
/// Its <see cref="Transformable.Position"/> is where its top-left corner goes. Several sprites can share one
/// <see cref="Rendering.Texture"/>.
/// </remarks>
public sealed class Sprite : Transformable, IDrawable
{
    private readonly TriangleBuffer _triangles = new();

    private int _textureVersion;

    /// <summary>
    /// Creates a sprite that shows a whole image.
    /// </summary>
    /// <param name="texture">The image the sprite shows.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    public Sprite(Texture texture)
    {
        ArgumentNullException.ThrowIfNull(texture);
        Texture = texture;
    }

    /// <summary>
    /// Creates a sprite that shows a part of an image, such as one frame of a sprite sheet.
    /// </summary>
    /// <param name="texture">The image the sprite shows.</param>
    /// <param name="region">The part of the image to show, in pixels of the image.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    public Sprite(Texture texture, RectI region)
    {
        ArgumentNullException.ThrowIfNull(texture);

        Texture = texture;
        Region = region;
    }

    /// <summary>
    /// Creates a sprite that shows a whole image, at the given position.
    /// </summary>
    /// <param name="texture">The image the sprite shows.</param>
    /// <param name="position">Where the top-left corner goes, in units.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    public Sprite(Texture texture, Point position) : this(texture) => Position = position;

    /// <summary>
    /// Creates a sprite that shows a part of an image, at the given position.
    /// </summary>
    /// <param name="texture">The image the sprite shows.</param>
    /// <param name="position">Where the top-left corner goes, in units.</param>
    /// <param name="region">The part of the image to show, in pixels of the image.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    public Sprite(Texture texture, Point position, RectI region) : this(texture, region) => Position = position;

    /// <summary>
    /// Gets or sets the color the image is multiplied by. White by default, which leaves the image as it is. Its alpha
    /// fades the sprite.
    /// </summary>
    public Color Color
    {
        get;
        set => Change(ref field, value);
    } = Color.White;

    /// <summary>
    /// Gets or sets the part of <see cref="Texture"/> the sprite shows, in pixels of the image. <see langword="null"/> by
    /// default, which shows the whole image. The size of that part is the size of the sprite, in units.
    /// </summary>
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
    /// Gets or sets the image the sprite shows. A <see cref="Region"/> your game chose stays the same with a new image.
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
    /// Draws the sprite on the canvas.
    /// </summary>
    /// <param name="canvas">The canvas your <c>Draw</c> method received.</param>
    /// <exception cref="ArgumentNullException"><paramref name="canvas"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The game has exited, and the texture is gone.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the sprite.</exception>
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
