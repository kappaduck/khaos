// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Animation"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private Sprite _kosmos;
    private float _speed = 220f;

    protected override void Initialize()
    {
        Background = new Color(24, 62, 104);

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = new Sprite(sheet, Bounds.Center) { Origin = new Point(8f, 8f), Scale = new Vector2(10f, 10f) };
    }

    protected override void FixedUpdate(GameTime time)
    {
        _kosmos.Position += new Vector2(_speed * time.Delta, 0f);

        if (_kosmos.Position.X is < 100f or > 860f)
            _speed = MathF.CopySign(_speed, 480f - _kosmos.Position.X);
    }

    // <animate>
    protected override void Update(GameTime time)
    {
        int picture = (int)(time.Total * 6.0) % 4;

        _kosmos.Region = new RectI(picture * 16, 0, 16, 16);
        _kosmos.Scale = new Vector2(_speed < 0f ? -10f : 10f, 10f);
    }
    // </animate>

    protected override void Draw(Canvas canvas, Frame frame) => canvas.Draw(_kosmos);
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
