// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class PaintingGame() : Game2D("Painting", 320, 180)
{
    internal Color? Corner { get; private set; }

    protected internal override void Draw(Canvas canvas, in Frame frame)
    {
        canvas.Clear(Color.Teal);
        Corner = SDLRender.ReadPixel(Window, 0, 0);
    }

    protected internal override void Initialize() => Background = Color.Teal;
}
