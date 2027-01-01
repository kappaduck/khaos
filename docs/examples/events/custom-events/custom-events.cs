// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Custom events"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public readonly record struct DropFell(Point Place);

[CustomEvents(typeof(DropFell))]
public readonly partial struct PondEvents;

public sealed class Game() : Game2D(960, 540)
{
    private readonly Drop[] _drops = new Drop[12];
    private readonly List<Ripple> _ripples = [];

    private float _hop;
    private Sprite _kosmos;

    protected override void Initialize()
    {
        Background = new Color(24, 62, 104);

        Texture image = Assets.Load(Assets.Kosmos);
        image.PixelArt = true;

        _kosmos = new Sprite(image) { Origin = new Point(48f, 48f), Scale = new Vector2(2f, 2f) };

        for (int i = 0; i < _drops.Length; i++)
            _drops[i] = new Drop(i * 0.15f);
    }

    // <event>
    protected override void OnEvent(Event e)
    {
        if (e is CustomEvent { PondEvents: DropFell drop })
        {
            _ripples.Add(new Ripple(drop.Place));

            if (Point.Distance(drop.Place, Bounds.Center) < 160f)
                _hop = 1f;
        }
    }
    // </event>

    protected override void FixedUpdate(GameTime time)
    {
        foreach (Drop drop in _drops)
            drop.Fall(time.Delta);

        foreach (Ripple ripple in _ripples)
            ripple.Grow(time.Delta);

        _ripples.RemoveAll(ripple => ripple.Gone);

        _hop = MathF.Max(_hop - (3f * time.Delta), 0f);
        _kosmos.Position = Bounds.Center - new Vector2(0f, 30f * MathF.Sin(_hop * MathF.PI));
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Ripple ripple in _ripples)
            canvas.Draw(ripple);

        canvas.Draw(_kosmos);

        foreach (Drop drop in _drops)
            canvas.Draw(drop);
    }
}

public sealed class Drop(float wait) : IDrawable
{
    private Point _ground = NewPlace();
    private float _height = 600f + (wait * 700f);

    public void Draw(Canvas canvas)
        => canvas.DrawLine(_ground - new Vector2(0f, _height), _ground - new Vector2(0f, _height + 24f), Color.LightCyan, 3f);

    // <fall>
    public void Fall(float seconds)
    {
        _height -= 700f * seconds;

        if (_height > 0f)
            return;

        EventQueue.TryPush(new DropFell(_ground));

        _ground = NewPlace();
        _height = 600f;
    }
    // </fall>

    private static Point NewPlace() => new(Random.Shared.Next(40, 920), Random.Shared.Next(60, 500));
}

public sealed class Ripple(Point place) : IDrawable
{
    private float _age;

    public bool Gone => _age >= 1f;

    public void Draw(Canvas canvas) => canvas.Draw(new Circle(place, 10f + (_age * 90f)), Color.LightCyan.WithOpacity(1f - _age), 3f);

    public void Grow(float seconds) => _age += seconds;
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
