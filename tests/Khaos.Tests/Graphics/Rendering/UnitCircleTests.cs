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
        Vector2[] expected = new Vector2[segments];

        for (int segment = 0; segment < segments; segment++)
        {
            (float sin, float cos) = MathF.SinCos(segment * MathF.Tau / segments);
            expected[segment] = new Vector2(cos, sin);
        }

        bool same = UnitCircle.DirectionsOf(segments).SequenceEqual(expected);

        await same.Should().BeTrue();
    }

    public static IEnumerable<int> EverySize()
    {
        for (int segments = CircleSegments.SegmentsPerStep; segments <= CircleSegments.Maximum; segments += CircleSegments.SegmentsPerStep)
            yield return segments;
    }
}
