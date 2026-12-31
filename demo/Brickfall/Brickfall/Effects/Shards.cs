// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Effects;

internal sealed class Shards(int width, Random random) : IDrawable
{
    private const int Capacity = 800;
    private const float Gravity = 900f;
    private const int PiecesAcross = 4;
    private const int PiecesDown = 2;
    private const int PiecesPerSplash = 24;

    private readonly Shard[] _shards = new Shard[Capacity];

    private int _next;

    public void Break(Rect bounds, Color color, float strength)
    {
        Size size = new(bounds.Width / PiecesAcross, bounds.Height / PiecesDown);

        for (int i = 0; i < PiecesAcross * PiecesDown; i++)
        {
            Point position = bounds.Position + new Vector2(((i % PiecesAcross) + 0.5f) * size.Width, ((i / PiecesAcross) + 0.5f) * size.Height);
            Vector2 outward = (position - bounds.Center) * (4f + (4f * strength));

            Throw(position, size, color, outward + new Vector2(Between(-60f, 60f), Between(-220f, -20f)));
        }
    }

    public void Celebrate(float height)
    {
        ReadOnlySpan<Color> colors = Palette.Rows;

        for (int i = 0; i < colors.Length; i++)
            Splash(new Point((i + 0.5f) * width / colors.Length, height), colors[i]);
    }

    public void Draw(Canvas canvas)
    {
        foreach (Shard shard in _shards)
        {
            if (shard.Life > 0f)
                Draw(canvas, shard);
        }
    }

    public void Splash(Point center, Color color)
    {
        for (int i = 0; i < PiecesPerSplash; i++)
        {
            Vector2 outward = Vector2.FromAngle(Angle.FromDegrees(Between(0f, 360f)), Between(80f, 480f));
            Throw(center, new Size(8f, 8f), color, outward + (Vector2.Up * 240f));
        }
    }

    public void Update(float seconds)
    {
        foreach (ref Shard shard in _shards.AsSpan())
        {
            if (shard.Life <= 0f)
                continue;

            shard.Life -= seconds;
            shard.Velocity += Vector2.Down * (Gravity * seconds);
            shard.Position += shard.Velocity * seconds;
            shard.Rotation += shard.Spin * seconds;
        }
    }

    private void Throw(Point position, Size size, Color color, Vector2 velocity)
    {
        _shards[_next] = new Shard
        {
            Color = color,
            Life = Between(0.6f, 1.1f),
            Position = position,
            Size = size,
            Spin = Angle.FromDegrees(Between(-540f, 540f)),
            Velocity = velocity
        };

        _next = (_next + 1) % Capacity;
    }

    private float Between(float least, float most) => float.Lerp(least, most, random.NextSingle());

    private static void Draw(Canvas canvas, Shard shard)
    {
        float left = MathF.Min(shard.Life * 2f, 1f);
        Rect piece = new(shard.Size.Width * -0.5f, shard.Size.Height * -0.5f, shard.Size.Width, shard.Size.Height);

        using (canvas.Push(Transform.Create(shard.Position, shard.Rotation, new Vector2(left, left))))
            canvas.Fill(piece, shard.Color.WithOpacity(left));
    }
}
