// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Fit the window"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(320, 180)
{
    private float _deck;

    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void Update(GameTime time) => _deck = 120f + (3f * MathF.Sin((float)time.Total * 2f));

    // <harbor>
    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Fill(new Circle(new Point(262f, 38f), 14f), Color.Khaki);
        canvas.Fill(new Rect(0f, 128f, 320f, 52f), Color.Teal);

        canvas.DrawLine(new Point(160f, _deck), new Point(160f, _deck - 36f), Color.White, 2f);
        canvas.Fill(new Rect(162f, _deck - 34f, 16f, 12f), Color.Tomato);
        canvas.Fill(new Rect(136f, _deck, 48f, 10f), Color.SaddleBrown);

        canvas.Draw(Bounds, Color.Gold, 2f);
    }
    // </harbor>
}
// </game>
