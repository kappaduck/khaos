// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Triangles"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private const int Strips = 48;

    private readonly Vertex[] _sky = new Vertex[6];
    private readonly Vertex[] _water = new Vertex[Strips * 6];

    protected override void Initialize()
        => Rectangle(_sky, 0, new Point(0f, 0f), new Point(960f, 0f), 540f, Color.MidnightBlue, Color.LightSalmon);

    protected override void Update(GameTime time)
    {
        for (int i = 0; i < Strips; i++)
            Rectangle(_water, i * 6, Wave(i, time), Wave(i + 1, time), 540f, Color.DarkTurquoise, Color.MidnightBlue);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.DrawTriangles(_sky);
        canvas.Fill(new Circle(new Point(480f, 320f), 70f), Color.Gold);
        canvas.DrawTriangles(_water);
    }

    private static Point Wave(int strip, GameTime time)
        => new(strip * 960f / Strips, 340f + (14f * MathF.Sin((strip * 0.3f) + ((float)time.Total * 2f))));

    // <rectangle>
    private static void Rectangle(Vertex[] vertices, int first, Point left, Point right, float bottom, Color top, Color down)
    {
        Point bottomLeft = new(left.X, bottom);
        Point bottomRight = new(right.X, bottom);

        vertices[first] = new Vertex(left, top);
        vertices[first + 1] = new Vertex(right, top);
        vertices[first + 2] = new Vertex(bottomRight, down);

        vertices[first + 3] = new Vertex(left, top);
        vertices[first + 4] = new Vertex(bottomRight, down);
        vertices[first + 5] = new Vertex(bottomLeft, down);
    }
    // </rectangle>
}
// </game>
