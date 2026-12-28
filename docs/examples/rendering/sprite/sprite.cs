// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="A sprite"

return KhaosApplication.CreateBuilder(args)
                       .Build<RockingDuck>()
                       .Run();

internal sealed class RockingDuck() : Game2D(960, 540)
{
    private Sprite _duck = null!;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        Texture texture = Assets.Load(Assets.Duck);
        texture.PixelArt = true;

        _duck = new Sprite(texture)
        {
            Position = Bounds.Center,
            Origin = new Point(texture.Size.Width / 2f, texture.Size.Height / 2f),
            Scale = new Vector2(3f, 3f)
        };
    }

    protected override void Update(in GameTime time)
    {
        float wave = (float)Math.Sin(time.Total * Math.PI);

        _duck.Rotation = Angle.FromDegrees(15f * wave);
        _duck.Color = Color.Lerp(Color.White, Color.Gold, (wave + 1f) / 2f);
    }

    protected override void Draw(Canvas canvas, in Frame frame) => canvas.Draw(_duck);
}

[AssetFolder("assets")]
internal static partial class Assets;
