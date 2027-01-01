// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="A camera"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Rect _pond = new(0f, 0f, 2400f, 1350f);

    private readonly Camera2D _camera = new(new SizeI(960, 540)) { Bounds = _pond };
    private readonly List<Circle> _lilies = [];

    private Sprite _kosmos;

    protected override void Initialize()
    {
        Background = new Color(24, 62, 104);

        Texture image = Assets.Load(Assets.Kosmos);
        image.PixelArt = true;

        _kosmos = new Sprite(image) { Origin = new Point(48f, 48f) };

        Random random = new(4);

        for (int i = 0; i < 70; i++)
            _lilies.Add(new Circle(new Point(random.Next(2400), random.Next(1350)), random.Next(15, 50)));
    }

    protected override void Update(GameTime time)
    {
        float turn = (float)time.Total * 0.5f;

        _kosmos.Position = _pond.Center + new Vector2(1000f * MathF.Cos(turn), 500f * MathF.Sin(turn));
        _kosmos.Scale = new Vector2(MathF.Sin(turn) > 0f ? -1f : 1f, 1f);

        _camera.Center = _kosmos.Position;
    }

    // <camera>
    protected override void Draw(Canvas canvas, Frame frame)
    {
        using (canvas.Push(_camera))
        {
            foreach (Circle lily in _lilies)
                canvas.Fill(lily, Color.SeaGreen);

            canvas.Draw(_kosmos);
        }

        DrawMap(canvas);
    }
    // </camera>

    private void DrawMap(Canvas canvas)
    {
        Point corner = new(780f, 20f);

        canvas.Fill(new Rect(corner.X, corner.Y, 160f, 90f), Color.Black.WithOpacity(0.5f));
        canvas.Fill(new Circle(corner + new Vector2(_kosmos.Position.X / 15f, _kosmos.Position.Y / 15f), 5f), Color.Gold);
    }
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
