// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="The background"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private Circle _sun;

    // <day>
    protected override void Update(GameTime time)
    {
        // 0 in the night, 1 at noon
        float light = (MathF.Sin((float)time.Total * MathF.Tau / 8f) + 1f) / 2f;

        Background = Color.Lerp(Color.MidnightBlue, Color.SkyBlue, light);
        _sun = new Circle(new Point(480f, 500f - (light * 340f)), 60f);
    }
    // </day>

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Fill(_sun, Color.Gold);
        canvas.Fill(new Rect(0f, 400f, 960f, 140f), Color.DarkSlateBlue);
    }
}
// </game>
