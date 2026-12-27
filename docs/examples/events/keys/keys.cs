// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Keys"

return KhaosApplication.CreateBuilder(args)
                       .Build<Lamp>()
                       .Run();

internal sealed class Lamp() : Game2D(960, 540)
{
    private Color _light = Color.Black;

    protected override void Initialize() => Background = Color.DarkSlateGray;

    protected override void OnEvent(in Event e)
    {
        switch (e)
        {
            case KeyPressed { Code: Scancode.R }:
                _light = _light with { R = 255 };
                break;

            case KeyReleased { Code: Scancode.R }:
                _light = _light with { R = 0 };
                break;

            case KeyPressed { Code: Scancode.G }:
                _light = _light with { G = 255 };
                break;

            case KeyReleased { Code: Scancode.G }:
                _light = _light with { G = 0 };
                break;

            case KeyPressed { Code: Scancode.B }:
                _light = _light with { B = 255 };
                break;

            case KeyReleased { Code: Scancode.B }:
                _light = _light with { B = 0 };
                break;

            case KeyPressed { Code: Scancode.Escape }:
                Exit();
                break;
        }
    }

    protected override void Draw(Canvas canvas, in Frame frame) => canvas.Fill(new Circle(Bounds.Center, 120f), _light);
}
