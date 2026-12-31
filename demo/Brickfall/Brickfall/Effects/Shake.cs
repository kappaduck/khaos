// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Effects;

internal sealed class Shake(int width, int height)
{
    private const float FadePerSecond = 2.2f;
    private const float FarthestMove = 22f;
    private const float FarthestTurn = 1.5f;

    private readonly Point _middle = new(width / 2f, height / 2f);

    private float _seconds;
    private float _strength;

    public Camera2D Camera { get; } = new(new SizeI(width, height));

    public void Add(float strength) => _strength = MathF.Min(_strength + strength, 1f);

    public void Update(float seconds)
    {
        _strength = MathF.Max(_strength - (FadePerSecond * seconds), 0f);
        _seconds += seconds;

        float reach = _strength * _strength;

        Camera.Center = _middle + (new Vector2(MathF.Sin(_seconds * 71f), MathF.Sin(_seconds * 93f)) * (reach * FarthestMove));
        Camera.Rotation = Angle.FromDegrees(MathF.Sin(_seconds * 57f) * reach * FarthestTurn);
    }
}
