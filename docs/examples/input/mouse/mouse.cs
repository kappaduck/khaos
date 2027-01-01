// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Mouse"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private readonly List<Circle> _lilies = [];

    private Sprite _kosmos;
    private float _size = 40f;

    protected override void Initialize()
    {
        Background = new Color(24, 62, 104);

        Texture image = Assets.Load(Assets.Kosmos);
        image.PixelArt = true;

        _kosmos = new Sprite(image, Bounds.Center) { Origin = new Point(48f, 48f) };
    }

    // <mouse>
    protected override void FixedUpdate(GameTime time)
    {
        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            _lilies.Add(new Circle(click, _size));

        if (Mouse.WasPressed(MouseButton.Right, out Point target))
            _lilies.RemoveAll(lily => lily.Contains(target));
    }

    protected override void Update(GameTime time)
    {
        _size = Math.Clamp(_size + (5f * Mouse.Wheel.Y), 10f, 90f);
        _kosmos.Scale = new Vector2(Mouse.Position.X < _kosmos.Position.X ? -2f : 2f, 2f);
    }
    // </mouse>

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Circle lily in _lilies)
            canvas.Fill(lily, Color.SeaGreen);

        canvas.Draw(_kosmos);

        if (Mouse.InWindow)
            canvas.Draw(new Circle(Mouse.Position, _size), Color.White, 2f);
    }
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
