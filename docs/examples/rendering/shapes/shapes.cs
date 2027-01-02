// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Shapes"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    // <shapes>
    private readonly CircleShape _moon = new(new Point(740f, 130f), 55f) { FillColor = Color.Khaki };

    private readonly PolygonShape _hull = new([new Point(-130f, 0f), new Point(130f, 0f), new Point(85f, 60f), new Point(-85f, 60f)])
    {
        FillColor = Color.SaddleBrown,
        OutlineColor = Color.BurlyWood,
        OutlineThickness = 6f
    };

    private readonly PolygonShape _sail = new([new Point(0f, -170f), new Point(95f, -20f), new Point(0f, -20f)]) { FillColor = Color.Tomato };
    private readonly PolygonShape _star = new(StarCorners()) { FillColor = Color.Gold, Position = new Point(200f, 140f) };
    // </shapes>

    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void Update(GameTime time)
    {
        float seconds = (float)time.Total;
        float size = 1f + (0.1f * MathF.Sin(seconds * 2f));

        _moon.Scale = new Vector2(size, size);
        _star.Rotation = Angle.FromDegrees(40f) * seconds;

        _hull.Position = new Point(480f, 365f + (10f * MathF.Sin(seconds * 1.5f)));
        _hull.Rotation = Angle.FromDegrees(4f * MathF.Sin(seconds * 1.5f));

        _sail.Position = _hull.Position;
        _sail.Rotation = _hull.Rotation;
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Draw(_moon);
        canvas.Draw(_star);
        canvas.Draw(_sail);
        canvas.Draw(_hull);

        canvas.Fill(new Rect(0f, 410f, 960f, 130f), Color.DarkSlateBlue);
    }

    // Ten corners around the middle, one far, then one near
    private static Point[] StarCorners()
    {
        Point[] corners = new Point[10];

        for (int i = 0; i < corners.Length; i++)
            corners[i] = Point.Zero + Vector2.FromAngle(Angle.FromDegrees((i * 36f) - 90f), i % 2 == 0 ? 50f : 21f);

        return corners;
    }
}
// </game>
