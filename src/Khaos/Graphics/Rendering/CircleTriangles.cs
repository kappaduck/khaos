// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Runtime.Intrinsics;

namespace KappaDuck.Khaos.Graphics.Rendering;

internal static class CircleTriangles
{
    private static readonly int[] _disc = ComputeLargestDisc();
    private static readonly int[] _ring = ComputeLargestRing();

    internal static void WriteDisc(int segments, int firstVertex, Span<int> indices)
    {
        indices = indices[..ShapeGeometry.DiscIndices(segments)];
        Shift(_disc.AsSpan(0, indices.Length), firstVertex, indices);

        indices[^1] = firstVertex + 1;
    }

    internal static void WriteRing(int segments, int firstVertex, Span<int> indices)
    {
        indices = indices[..ShapeGeometry.RingIndices(segments)];
        Shift(_ring.AsSpan(0, indices.Length), firstVertex, indices);

        indices[^5] = firstVertex;
        indices[^4] = firstVertex + 1;
        indices[^2] = firstVertex + 1;
    }

    private static void Shift(ReadOnlySpan<int> source, int firstVertex, Span<int> indices)
    {
        ReadOnlySpan<Vector128<int>> from = unsafe (MemoryMarshal.Cast<int, Vector128<int>>(source));
        Span<Vector128<int>> to = unsafe (MemoryMarshal.Cast<int, Vector128<int>>(indices));
        Vector128<int> first = Vector128.Create(firstVertex);

        for (int i = 0; i < from.Length && i < to.Length; i++)
            to[i] = from[i] + first;
    }

    private static int[] ComputeLargestDisc()
    {
        int[] indices = new int[ShapeGeometry.DiscIndices(CircleSegments.Maximum)];

        for (int segment = 0; segment < CircleSegments.Maximum; segment++)
        {
            indices[(segment * 3) + 1] = segment + 1;
            indices[(segment * 3) + 2] = segment + 2;
        }

        return indices;
    }

    private static int[] ComputeLargestRing()
    {
        int[] indices = new int[ShapeGeometry.RingIndices(CircleSegments.Maximum)];

        for (int segment = 0; segment < CircleSegments.Maximum; segment++)
        {
            int outer = segment * 2;
            ReadOnlySpan<int> quad = [outer, outer + 2, outer + 3, outer, outer + 3, outer + 1];

            quad.CopyTo(indices.AsSpan(segment * 6));
        }

        return indices;
    }
}
