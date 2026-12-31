// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Benchmarks.Engine;

internal sealed class DrawingGame(Action<Canvas> draw, Action<AssetLibrary>? load = null) : Game2D("Benchmarks", Width, Height)
{
    internal const int Height = 720;
    internal const int Width = 1280;

    protected internal override void Draw(Canvas canvas, Frame frame) => draw(canvas);

    protected internal override void Initialize() => load?.Invoke(Assets);
}
