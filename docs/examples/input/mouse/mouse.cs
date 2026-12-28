// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Mouse"

return KhaosApplication.CreateBuilder(args)
                       .Build<Stamps>()
                       .Run();

internal sealed class Stamps() : Game2D(960, 540)
{
    private const float LargestBrush = 64f;
    private const float SmallestBrush = 4f;

    private readonly Point[] _centers = new Point[128];
    private readonly float[] _radii = new float[128];

    private float _brush = 16f;
    private int _next;
    private int _stamps;

    protected override void Initialize()
    {
        Background = Color.DarkSlateGray;
        Mouse.CursorVisible = false;
    }

    protected override void Update(in GameTime time)
    {
        _brush = Math.Clamp(_brush + (4f * Mouse.Wheel.Y), SmallestBrush, LargestBrush);

        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            Stamp(click);

        if (Mouse.WasPressed(MouseButton.Middle))
            _stamps = _next = 0;
    }

    private void Stamp(Point center)
    {
        _centers[_next] = center;
        _radii[_next] = _brush;

        _next = (_next + 1) % _centers.Length;
        _stamps = Math.Min(_stamps + 1, _centers.Length);
    }

    protected override void Draw(Canvas canvas, in Frame frame)
    {
        for (int i = 0; i < _stamps; i++)
            canvas.Fill(new Circle(_centers[i], _radii[i]), Color.Coral);

        if (!Mouse.InWindow)
            return;

        if (Mouse.IsDown(MouseButton.Right))
            canvas.Fill(new Circle(Mouse.Position, _brush), Color.Khaki);

        canvas.Draw(new Circle(Mouse.Position, _brush), Color.White, 2f);
    }
}
