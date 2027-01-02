// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="A sprite"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private Sprite _kosmos;

    // <load>
    protected override void Initialize()
    {
        Background = new Color(24, 62, 104);

        Texture image = Assets.Load(Assets.Kosmos);
        image.PixelArt = true;

        _kosmos = new Sprite(image, Bounds.Center)
        {
            Origin = new Point(48f, 48f),
            Scale = new Vector2(3f, 3f)
        };
    }
    // </load>

    protected override void Update(GameTime time)
    {
        float wave = MathF.Sin((float)time.Total * 3f);

        _kosmos.Rotation = Angle.FromDegrees(15f * wave);
        _kosmos.Color = Color.Lerp(Color.White, Color.Gold, (wave + 1f) / 2f);
    }

    protected override void Draw(Canvas canvas, Frame frame) => canvas.Draw(_kosmos);
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
