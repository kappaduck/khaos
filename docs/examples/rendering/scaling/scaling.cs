// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Scaling"

KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);

builder.ConfigureWindow(static window =>
{
    window.Width = 960;
    window.Height = 540;
    window.Resizable = true;
});

return builder.Build<Harbor>().Run();

internal sealed class Harbor() : Game2D(320, 180)
{
    private float _swell;

    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void Update(in GameTime time) => _swell = 3f * (float)Math.Sin(time.Total * 2.0);

    protected override void Draw(Canvas canvas, in Frame frame)
    {
        canvas.Fill(new Circle(new Point(262f, 38f), 14f), Color.Khaki);
        canvas.Fill(new Rect(0f, 128f, 320f, 52f), Color.Teal);

        float deck = 120f + _swell;

        canvas.DrawLine(new Point(160f, deck), new Point(160f, deck - 36f), Color.White, 2f);
        canvas.Fill(new Rect(162f, deck - 34f, 16f, 12f), Color.Tomato);
        canvas.Fill(new Rect(136f, deck, 48f, 10f), Color.SaddleBrown);

        canvas.Draw(Bounds, Color.Gold, 2f);
    }
}
