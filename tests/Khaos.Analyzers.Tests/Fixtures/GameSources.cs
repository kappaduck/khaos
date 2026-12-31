// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Tests.Fixtures;

internal static class GameSources
{
    internal static string Draw(string body) => $$"""
        using KappaDuck.Khaos;
        using KappaDuck.Khaos.Graphics;
        using KappaDuck.Khaos.Mathematics;
        using System;
        using System.Numerics;

        namespace Meadow;

        public sealed class Pond() : Game2D(320, 180)
        {
            private readonly RectangleShape _box = new(new Size(5f, 5f));
            private readonly Rect _home = new(0f, 0f, 5f, 5f);
            private Rect _area = new(0f, 0f, 10f, 10f);
            private Vector2 _speed;

            private Point Goal { get; } = new(1f, 1f);

            protected override void Draw(Canvas canvas, Frame frame)
            {
                {{body}}
            }
        }
        """;
}
