// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// Shows a part of a level that is larger than the game. It can move, zoom and turn.
/// </summary>
/// <remarks>
/// Draw the level through it with <see cref="Canvas.Push(Camera2D)"/>. A new camera starts at the top-left corner of
/// the level.
/// </remarks>
public sealed class Camera2D
{
    /// <summary>
    /// Creates a camera that fills the whole game.
    /// </summary>
    /// <param name="size">The size of the game, in units.</param>
    /// <exception cref="ArgumentOutOfRangeException">The width or the height of <paramref name="size"/> is less than 1.</exception>
    public Camera2D(SizeI size) : this(WholeGame(size))
    {
    }

    /// <summary>
    /// Creates a camera that fills a part of the game, such as one half for a second player or a corner for a map.
    /// </summary>
    /// <param name="viewport">The part of the game to fill, in units.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="viewport"/> has a negative size, or a number that is not finite.</exception>
    public Camera2D(Rect viewport)
    {
        ThrowIfUnusable(viewport);

        Viewport = viewport;
        Center = new Point(viewport.Width * 0.5f, viewport.Height * 0.5f);
    }

    /// <summary>
    /// The limits of the level, which the camera never shows past. <see langword="null"/> by default, without a limit.
    /// </summary>
    /// <remarks>
    /// When the level is smaller than what the camera shows, it stays in the middle.
    /// </remarks>
    /// <exception cref="ArgumentException">The size of the limits is negative or not a number.</exception>
    public Rect? Bounds
    {
        get;
        set
        {
            if (value is { IsEmpty: true })
                throw new ArgumentException("The bounds must have a width and a height of 0 or more.", nameof(value));

            field = value;
        }
    }

    /// <summary>
    /// The point of the level to show in the middle, in units. <see cref="Bounds"/> can stop the camera before it.
    /// </summary>
    public Point Center { get; set; }

    /// <summary>
    /// How much the camera is turned, clockwise. The level turns the other way on the screen.
    /// </summary>
    public Angle Rotation { get; set; }

    /// <summary>
    /// The transform that takes a point of the level to its place in the game.
    /// </summary>
    public Transform Transform => Place(new Point(Viewport.X + (Viewport.Width * 0.5f), Viewport.Y + (Viewport.Height * 0.5f)));

    /// <summary>
    /// The part of the game that the camera fills, in units.
    /// </summary>
    /// <remarks>
    /// When it moves, its edges go from one whole unit to the next, and what it shows stays smooth.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The size is negative, or a number is not finite.</exception>
    public Rect Viewport
    {
        get;
        set
        {
            ThrowIfUnusable(value);
            field = value;
        }
    }

    /// <summary>
    /// The part of the level that the camera shows, in units.
    /// </summary>
    /// <remarks>
    /// When the camera is turned, it is the rectangle around this part.
    /// </remarks>
    public Rect VisibleArea
    {
        get
        {
            _ = Transform.TryInvert(out Transform gameToLevel);
            return gameToLevel.TransformRect(Viewport);
        }
    }

    /// <summary>
    /// How large the level looks. At 2, everything is twice as large, and at 0.5, twice as small. 1 by default.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is 0 or less, or not finite.</exception>
    public float Zoom
    {
        get;
        set
        {
            if (!float.IsFinite(value) || value <= 0f)
                throw new ArgumentOutOfRangeException(nameof(value), value, "The zoom must be a finite number greater than 0.");

            field = value;
        }
    } = 1f;

    internal Transform ViewTransform
    {
        get
        {
            RectI whole = WholeViewport;
            return Place(new Point(Viewport.X - whole.X + (Viewport.Width * 0.5f), Viewport.Y - whole.Y + (Viewport.Height * 0.5f)));
        }
    }

    internal RectI WholeViewport
    {
        get
        {
            int left = (int)MathF.Round(Viewport.X);
            int top = (int)MathF.Round(Viewport.Y);
            int right = (int)MathF.Round(Viewport.Right);
            int bottom = (int)MathF.Round(Viewport.Bottom);

            return new RectI(left, top, right - left, bottom - top);
        }
    }

    /// <summary>
    /// Gives the place of a point of the level in the game, such as to write a name over a tank.
    /// </summary>
    /// <param name="point">The point of the level, in units.</param>
    /// <returns>Its place in the game, in units.</returns>
    public Point ToScreen(Point point) => Transform.TransformPoint(point);

    /// <summary>
    /// Gives the point of the level at a place in the game, such as under the mouse.
    /// </summary>
    /// <param name="point">The place in the game, in units.</param>
    /// <returns>The point of the level, in units.</returns>
    public Point ToWorld(Point point)
    {
        _ = Transform.TryInvert(out Transform gameToLevel);
        return gameToLevel.TransformPoint(point);
    }

    private Transform Place(Point middle) => Transform.Create(middle, -Rotation, new Vector2(Zoom, Zoom), Aim());

    private Point Aim()
    {
        if (Bounds is not Rect bounds)
            return Center;

        float halfWidth = Viewport.Width * 0.5f / Zoom;
        float halfHeight = Viewport.Height * 0.5f / Zoom;
        float cos = MathF.Abs(Rotation.Cos);
        float sin = MathF.Abs(Rotation.Sin);

        float extentX = (cos * halfWidth) + (sin * halfHeight);
        float extentY = (sin * halfWidth) + (cos * halfHeight);

        return new Point(Confine(Center.X, bounds.X, bounds.Width, extentX), Confine(Center.Y, bounds.Y, bounds.Height, extentY));
    }

    private static float Confine(float center, float start, float length, float extent)
    {
        return extent * 2f >= length
            ? start + (length * 0.5f)
            : Math.Clamp(center, start + extent, start + length - extent);
    }

    private static void ThrowIfUnusable(Rect viewport, [CallerArgumentExpression(nameof(viewport))] string? name = null)
    {
        if (!float.IsFinite(viewport.X) || !float.IsFinite(viewport.Y) || !float.IsFinite(viewport.Width) || !float.IsFinite(viewport.Height)
            || viewport.Width < 0f || viewport.Height < 0f)
        {
            throw new ArgumentOutOfRangeException(name, viewport, "The viewport must have finite numbers and a width and a height of 0 or more.");
        }
    }

    private static RectI WholeGame(SizeI size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size.Width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size.Height);

        return new RectI(PointI.Zero, size);
    }
}
