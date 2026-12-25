// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Graphics.Rendering;

internal static class UnitCircle
{
    private const int LargestStep = CircleSegments.Maximum / CircleSegments.SegmentsPerStep;

    private static readonly Vector2[] _directions = ComputeEveryCircle();

    internal static ReadOnlySpan<Vector2> DirectionsOf(int segments)
        => _directions.AsSpan(StartOf(segments / CircleSegments.SegmentsPerStep), segments);

    private static Vector2[] ComputeEveryCircle()
    {
        Vector2[] directions = new Vector2[StartOf(LargestStep + 1)];

        for (int step = 1; step <= LargestStep; step++)
        {
            int segments = step * CircleSegments.SegmentsPerStep;
            Span<Vector2> circle = directions.AsSpan(StartOf(step), segments);

            for (int segment = 0; segment < segments; segment++)
            {
                (float sin, float cos) = MathF.SinCos(segment * MathF.Tau / segments);
                circle[segment] = new Vector2(cos, sin);
            }
        }

        return directions;
    }

    private static int StartOf(int step) => CircleSegments.SegmentsPerStep * step * (step - 1) / 2;
}
