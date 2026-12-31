// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics;

public sealed partial class Canvas
{
    private int _cameraDepth;
    private RectI _cameraViewport;
    private int _depth;
    private SDL_Vertex[] _transformed = [];
    private Transform[] _pushed = new Transform[8];

    /// <summary>
    /// Gets the transform applied to everything drawn now, made of the pushes still open.
    /// It is <see cref="Transform.Identity"/> outside of any push.
    /// </summary>
    public Transform Transform => _depth == 0 ? Transform.Identity : _pushed[_depth - 1];

    internal float PixelsPerUnit => _depth == 0 ? _renderer.PixelsPerUnit : _renderer.PixelsPerUnit * LargestStretch(_pushed[_depth - 1].Matrix);

    /// <summary>
    /// Moves, turns and scales everything drawn next by a transform, until the scope it returns is disposed.
    /// </summary>
    /// <remarks>
    /// Write it in a <see langword="using"/>. A push inside another one combines with it, so a group moves the
    /// groups inside it.
    /// </remarks>
    /// <param name="transform">The transform of the group, applied after the transform of each thing drawn inside it.</param>
    /// <returns>The scope that gives the previous transform back when it is disposed.</returns>
    public RenderScope Push(Transform transform)
    {
        GameThread.ThrowIfNotCurrent();

        if (_depth == _pushed.Length)
            Array.Resize(ref _pushed, _pushed.Length * 2);

        _pushed[_depth] = Transform * transform;
        _depth++;

        return new RenderScope(this, _depth);
    }

    /// <summary>
    /// Draws everything next through a camera, in its viewport, until the scope it returns is disposed.
    /// </summary>
    /// <remarks>
    /// Write it in a <see langword="using"/>, outside of any other push. What is drawn after the scope fills the whole
    /// game again.
    /// </remarks>
    /// <param name="camera">The camera to draw through.</param>
    /// <returns>The scope that gives the whole game back when it is disposed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="camera"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Another push is still open.</exception>
    public RenderScope Push(Camera2D camera)
    {
        ArgumentNullException.ThrowIfNull(camera);

        if (_depth != 0 && DiagnosticsFeature.IsSupported)
            throw new InvalidOperationException("A camera was pushed inside another push. Push the camera first: it is the root of what it shows.");

        _cameraViewport = camera.WholeViewport;
        SetViewport(_cameraViewport);

        RenderScope scope = Push(camera.ViewTransform);
        _cameraDepth = _depth;

        return scope;
    }

    internal void EndFrame()
    {
        if (_depth == 0)
            return;

        if (_cameraDepth != 0)
            ResetViewport();

        _depth = 0;

        if (DiagnosticsFeature.IsSupported)
            throw new InvalidOperationException("A Push of the canvas was never disposed during the frame. Write each one in a using, such as using (canvas.Push(transform)) { ... }.");
    }

    internal void Pop(int depth)
    {
        if (depth == _depth && depth > 0)
        {
            if (depth == _cameraDepth)
                ResetViewport();

            _depth--;
            return;
        }

        if (DiagnosticsFeature.IsSupported)
            throw new InvalidOperationException("A scope of Canvas.Push was disposed out of order or twice. Dispose the inner scope first, once, as a using does.");
    }

    private static float LargestStretch(Matrix3x2 matrix)
    {
        float x = (matrix.M11 * matrix.M11) + (matrix.M12 * matrix.M12);
        float y = (matrix.M21 * matrix.M21) + (matrix.M22 * matrix.M22);

        return MathF.Sqrt(MathF.Max(x, y));
    }

    private void ResetViewport()
    {
        _cameraDepth = 0;
        SetViewport(null);
    }

    private ReadOnlySpan<SDL_Vertex> ApplyTransform(ReadOnlySpan<SDL_Vertex> vertices)
    {
        if (_depth == 0)
            return vertices;

        Span<SDL_Vertex> transformed = RoomFor(vertices.Length);

        ShapeGeometry.Transform(vertices, Transform.Matrix, transformed);

        return transformed;
    }

    private Span<SDL_Vertex> RoomFor(int vertices)
    {
        if (_transformed.Length < vertices)
            Array.Resize(ref _transformed, Math.Max(vertices, _transformed.Length * 2));

        return _transformed.AsSpan(0, vertices);
    }

    private void SetViewport(RectI? viewport)
    {
        RectI area = viewport.GetValueOrDefault();

        SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderViewport(_renderer.Handle, viewport is null ? null : &area)));
    }
}
