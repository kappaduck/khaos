// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Touching"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private readonly List<Circle> _berries = [];
    private readonly Rect _log = new(460f, 130f, 50f, 280f);

    private Sprite _kosmos;

    private Circle Body => new(_kosmos.Position, 38f);

    protected override void Initialize()
    {
        Background = new Color(24, 62, 104);

        Texture image = Assets.Load(Assets.Kosmos);
        image.PixelArt = true;

        _kosmos = new Sprite(image, new Point(200f, 270f)) { Origin = new Point(48f, 48f) };
    }

    protected override void FixedUpdate(GameTime time)
    {
        if (Mouse.IsDown(MouseButton.Left))
        {
            Vector2 move = _kosmos.Position.MoveTowards(Mouse.Position, 350f * time.Delta) - _kosmos.Position;

            Swim(new Vector2(move.X, 0f));
            Swim(new Vector2(0f, move.Y));
        }

        Eat();

        while (_berries.Count < 12)
            AddBerry();
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Circle berry in _berries)
            canvas.Fill(berry, Color.Tomato);

        canvas.Fill(_log, Color.SaddleBrown);
        canvas.Draw(_kosmos);
    }

    // <touching>
    private void Eat()
    {
        for (int i = _berries.Count - 1; i >= 0; i--)
        {
            if (_berries[i].Intersects(Body))
                _berries.RemoveAt(i);
        }
    }

    private void Swim(Vector2 move)
    {
        Point before = _kosmos.Position;
        _kosmos.Position += move;

        if (_log.Intersects(Body))
            _kosmos.Position = before;
    }
    // </touching>

    private void AddBerry()
    {
        Circle berry = new(new Point(Random.Shared.Next(40, 920), Random.Shared.Next(40, 500)), 12f);

        if (!_log.Intersects(berry))
            _berries.Add(berry);
    }
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
