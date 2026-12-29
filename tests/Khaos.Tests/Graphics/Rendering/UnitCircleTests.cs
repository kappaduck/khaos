// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

internal sealed class UnitCircleTests
{
    [Test]
    [MethodDataSource(nameof(EverySize))]
    public async Task DirectionsOfShouldGoAroundTheCircle(int segments)
    {
        IEnumerable<(float Sin, float Cos)> turns = Enumerable.Range(0, segments).Select(segment => MathF.SinCos(segment * MathF.Tau / segments));
        Vector2[] expected = [.. turns.Select(static turn => new Vector2(turn.Cos, turn.Sin))];

        bool same = UnitCircle.DirectionsOf(segments).SequenceEqual(expected);

        await same.Should().BeTrue();
    }

    public static IEnumerable<int> EverySize()
    {
        for (int segments = CircleSegments.SegmentsPerStep; segments <= CircleSegments.Maximum; segments += CircleSegments.SegmentsPerStep)
            yield return segments;
    }
}
