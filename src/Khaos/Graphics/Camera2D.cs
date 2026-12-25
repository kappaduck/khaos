// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// Shows a part of a level larger than the game, moved, zoomed and turned, in the whole game or in a part of it.
/// </summary>
/// <remarks>
/// Draw the level through it with <see cref="Canvas.Push(Camera2D)"/>. A new camera shows the level as it is, from
/// its corner (0, 0).
/// </remarks>
public sealed class Camera2D
{
    /// <summary>
    /// Creates a camera that fills the game, aimed at the middle of what it shows.
    /// </summary>
    /// <param name="size">The size of the game, in units.</param>
    /// <exception cref="ArgumentOutOfRangeException">The width or the height of <paramref name="size"/> is less than 1.</exception>
    public Camera2D(SizeI size) : this(WholeGame(size))
    {
    }

    /// <summary>
    /// Creates a camera that fills a part of the game, such as one half for a second player or a corner for a map.
    /// </summary>
    /// <param name="viewport">The part of the game it fills, in units. A <see cref="RectI"/> gives whole units.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="viewport"/> has a negative size, or a number that is not finite.</exception>
    public Camera2D(Rect viewport)
    {
        ThrowIfUnusable(viewport);

        Viewport = viewport;
        Center = new Point(viewport.Width * 0.5f, viewport.Height * 0.5f);
    }

    /// <summary>
    /// Gets or sets the area of the level the camera never shows past, such as the whole level. <see langword="null"/>
    /// by default, with no limit.
    /// </summary>
    /// <remarks>
    /// When the bounds are smaller than what the camera shows on an axis, the camera centers on them on that axis.
    /// </remarks>
    /// <exception cref="ArgumentException">The bounds have a negative size or a size that is not a number.</exception>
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
    /// Gets or sets the point of the level in the middle of the camera, in units. <see cref="Bounds"/> can stop the
    /// camera before it.
    /// </summary>
    public Point Center { get; set; }

    /// <summary>
    /// Gets or sets how much the camera is turned, clockwise. The level turns the other way on the screen.
    /// </summary>
    public Angle Rotation { get; set; }

    /// <summary>
    /// Gets the transform from the level to the game, through the camera and its viewport.
    /// </summary>
    public Transform Transform => Place(new Point(Viewport.X + (Viewport.Width * 0.5f), Viewport.Y + (Viewport.Height * 0.5f)));

    /// <summary>
    /// Gets or sets the part of the game the camera fills, in units. A <see cref="RectI"/> gives whole units.
    /// </summary>
    /// <remarks>
    /// A viewport that moves smoothly, such as a split screen that slides open, keeps what it shows smooth. Its edges
    /// move by whole units.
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
    /// Gets the area of the level the camera shows, in units. With a rotation, it is the box around what it shows.
    /// </summary>
    public Rect VisibleArea
    {
        get
        {
            _ = Transform.TryInvert(out Transform gameToLevel);
            return gameToLevel.TransformRect(Viewport);
        }
    }

    /// <summary>
    /// Gets or sets how large the camera shows the level. 1 by default; 2 shows everything twice as large, and 0.5
    /// shows twice as much of the level.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The zoom is 0 or less, or not a finite number.</exception>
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
    /// Finds where a point of the level is in the game, such as to write a name over a tank.
    /// </summary>
    /// <param name="point">The point of the level, in units.</param>
    /// <returns>The point in the game, in units.</returns>
    public Point ToScreen(Point point) => Transform.TransformPoint(point);

    /// <summary>
    /// Finds which point of the level is under a point of the game.
    /// </summary>
    /// <param name="point">The point of the game, in units.</param>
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
