// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Brickfall.Play;

namespace Brickfall.Hud;

internal sealed class BallsLeft : IDrawable
{
    private readonly CircleShape[] _lights = CreateLights();

    public int Count
    {
        get;
        set
        {
            field = value;

            for (int i = 0; i < _lights.Length; i++)
            {
                bool lit = i < value;

                _lights[i].FillColor = lit ? Color.White : Color.Transparent;
                _lights[i].OutlineThickness = lit ? 0f : 1.5f;
            }
        }
    }

    public void Draw(Canvas canvas)
    {
        foreach (CircleShape light in _lights)
            canvas.Draw(light);
    }

    private static CircleShape[] CreateLights()
    {
        CircleShape[] lights = new CircleShape[Match.StartingBalls];

        for (int i = 0; i < lights.Length; i++)
            lights[i] = new CircleShape(new Point(20f + (i * 20f), 20f), 6f) { OutlineColor = Color.LightSlateGray };

        return lights;
    }
}
