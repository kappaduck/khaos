// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Reload"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private const float ReloadTime = 0.25f;

    private readonly List<Bubble> _bubbles = [];

    private Sprite _kosmos;
    private float _reload;

    protected override void Initialize()
    {
        Background = new Color(24, 62, 104);

        Texture image = Assets.Load(Assets.Kosmos);
        image.PixelArt = true;

        _kosmos = new Sprite(image, Bounds.Center) { Origin = new Point(48f, 48f) };
    }

    // <shoot>
    protected override void FixedUpdate(GameTime time)
    {
        _reload -= time.Delta;

        if (_reload <= 0f && Mouse.IsDown(MouseButton.Left))
        {
            Vector2 direction = (Mouse.Position - _kosmos.Position).NormalizeOrZero();

            _bubbles.Add(new Bubble(_kosmos.Position, direction * 500f));
            _reload = ReloadTime;
        }

        foreach (Bubble bubble in _bubbles)
            bubble.Fly(time.Delta);

        _bubbles.RemoveAll(bubble => !Bounds.Contains(bubble.Place));
    }
    // </shoot>

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Bubble bubble in _bubbles)
            canvas.Draw(bubble);

        canvas.Draw(_kosmos);

        float ready = 1f - Math.Clamp(_reload / ReloadTime, 0f, 1f);
        canvas.Fill(new Rect(430f, 330f, 100f * ready, 8f), Color.Gold);
    }
}

public sealed class Bubble(Point place, Vector2 speed) : IDrawable
{
    public Point Place { get; private set; } = place;

    public void Draw(Canvas canvas) => canvas.Draw(new Circle(Place, 14f), Color.LightCyan, 3f);

    public void Fly(float seconds) => Place += speed * seconds;
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
