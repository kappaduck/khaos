// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics.Rendering;

internal static class CircleSegments
{
    private const float LargestGapInPixels = 0.25f;
    private const int Minimum = 8;

    internal const int Maximum = 128;
    internal const int SegmentsPerStep = 4;

    internal static int For(float radiusInPixels)
    {
        if (float.IsNaN(radiusInPixels) || radiusInPixels <= LargestGapInPixels)
            return Minimum;

        float needed = MathF.PI / MathF.Acos(1f - (LargestGapInPixels / radiusInPixels));

        if (needed >= Maximum)
            return Maximum;

        int segments = (int)MathF.Ceiling(needed / SegmentsPerStep) * SegmentsPerStep;

        return Math.Max(segments, Minimum);
    }
}
