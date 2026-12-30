// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics.Rendering;

internal static class PolygonGeometry
{
    private const float JustBeforeItCloses = 0.999f;
    private const float RoundingSlack = 1e-3f;
    private const int TriangleIndices = 3;

    internal static Rect BoundsOf(ReadOnlySpan<Point> points)
    {
        Vector2 smallest = (Vector2)points[0];
        Vector2 largest = smallest;

        foreach (Point point in points)
        {
            smallest = Vector2.Min(smallest, (Vector2)point);
            largest = Vector2.Max(largest, (Vector2)point);
        }

        return new Rect(smallest.X, smallest.Y, largest.X - smallest.X, largest.Y - smallest.Y);
    }

    internal static int FillIndices(int points) => Math.Max(points - 2, 0) * TriangleIndices;

    internal static void Inset(ReadOnlySpan<Point> points, int inside, float thickness, Span<Point> inner, Span<Vector2> moves, Span<int> hollows)
    {
        float inset = 0f;

        if (thickness > 0f)
        {
            hollows = hollows[..MeasureCorners(points, inside, moves, hollows)];
            inset = MathF.Min(thickness, LargestInset(points, inside, moves, hollows) * JustBeforeItCloses);
        }

        if (!(inset > 0f))
        {
            points.CopyTo(inner);
            return;
        }

        for (int i = 0; i < points.Length; i++)
            inner[i] = points[i] + (moves[i] * inset);
    }

    internal static int InsideOf(ReadOnlySpan<Point> points)
    {
        float area = 0f;

        for (int i = 2; i < points.Length; i++)
            area += Vector2.Cross(points[i - 1] - points[0], points[i] - points[0]);

        return float.IsFinite(area) ? MathF.Sign(area) : 0;
    }

    internal static void Triangulate(ReadOnlySpan<Point> points, int inside, Span<int> indices, Span<int> remaining, Span<int> hollows)
    {
        hollows = hollows[..FindHollows(points, inside, hollows)];

        for (int i = 0; i < points.Length; i++)
            remaining[i] = i;

        int corner = 0;
        int skipped = 0;
        int written = 0;

        while (remaining.Length >= TriangleIndices)
        {
            corner %= remaining.Length;
            bool sidesCross = skipped == remaining.Length;

            if (!sidesCross && !CanBeCut(points, remaining, hollows, corner, inside))
            {
                corner++;
                skipped++;
                continue;
            }

            indices[written] = remaining[Before(corner, remaining.Length)];
            indices[written + 1] = remaining[corner];
            indices[written + 2] = remaining[After(corner, remaining.Length)];
            written += TriangleIndices;

            remaining[(corner + 1)..].CopyTo(remaining[corner..]);
            remaining = remaining[..^1];
            skipped = 0;
        }
    }

    private static int MeasureCorners(ReadOnlySpan<Point> points, int inside, Span<Vector2> moves, Span<int> hollows)
    {
        int count = 0;

        for (int corner = 0; corner < points.Length; corner++)
        {
            (Vector2 before, Vector2 after) = SidesOf(points, corner);
            moves[corner] = CornerMove(before, after, inside);

            if (Vector2.Cross(before, after) * inside < 0f)
                hollows[count++] = corner;
        }

        return count;
    }

    private static float LargestInset(ReadOnlySpan<Point> points, int inside, ReadOnlySpan<Vector2> moves, ReadOnlySpan<int> hollows)
    {
        float largest = float.PositiveInfinity;

        for (int side = 0; side < points.Length; side++)
        {
            int end = After(side, points.Length);
            Vector2 along = points[end] - points[side];
            float length = along.Length();

            if (length == 0f)
                continue;

            along /= length;

            Vector2 toInside = along.PerpendicularClockwise * inside;
            Vector2 startMove = moves[side];
            Vector2 endMove = moves[end];

            if (!float.IsFinite(startMove.X + startMove.Y))
                return 0f;

            float shrink = Vector2.Dot(startMove - endMove, along);

            if (shrink > 0f)
                largest = MathF.Min(largest, length / shrink);

            foreach (int corner in hollows)
            {
                if (points[corner] == points[side] || points[corner] == points[end])
                    continue;

                Vector2 move = moves[corner];
                float distance = Vector2.Dot(points[corner] - points[side], toInside);
                float met = distance / (1f - Vector2.Dot(move, toInside));

                if (distance <= 0f || !(met > 0f) || met >= largest)
                    continue;

                Point meeting = points[corner] + (move * met);
                float slack = length * RoundingSlack;

                if (Vector2.Dot(meeting - (points[side] + (startMove * met)), along) >= -slack && Vector2.Dot(meeting - (points[end] + (endMove * met)), along) <= slack)
                    largest = met;
            }
        }

        return largest;
    }

    private static Vector2 CornerMove(Vector2 before, Vector2 after, int inside)
    {
        Vector2 first = Vector2.Normalize(before).PerpendicularClockwise * inside;
        Vector2 second = Vector2.Normalize(after).PerpendicularClockwise * inside;

        return (first + second) / (1f + Vector2.Dot(first, second));
    }

    private static (Vector2 Before, Vector2 After) SidesOf(ReadOnlySpan<Point> points, int corner)
    {
        int previous = Before(corner, points.Length);
        int next = After(corner, points.Length);

        while (previous != corner && points[previous] == points[corner])
            previous = Before(previous, points.Length);

        while (next != corner && points[next] == points[corner])
            next = After(next, points.Length);

        return (points[corner] - points[previous], points[next] - points[corner]);
    }

    private static int FindHollows(ReadOnlySpan<Point> points, int inside, Span<int> hollows)
    {
        int count = 0;

        for (int corner = 0; corner < points.Length; corner++)
        {
            (Vector2 before, Vector2 after) = SidesOf(points, corner);

            if (Vector2.Cross(before, after) * inside <= 0f)
                hollows[count++] = corner;
        }

        return count;
    }

    private static bool CanBeCut(ReadOnlySpan<Point> points, ReadOnlySpan<int> remaining, ReadOnlySpan<int> hollows, int corner, int inside)
    {
        Vector2 before = (Vector2)points[remaining[Before(corner, remaining.Length)]];
        Vector2 tip = (Vector2)points[remaining[corner]];
        Vector2 after = (Vector2)points[remaining[After(corner, remaining.Length)]];

        Vector2 toTip = tip - before;
        Vector2 toAfter = after - tip;
        Vector2 toBefore = before - after;

        float turn = Vector2.Cross(toTip, toAfter) * inside;

        if (turn <= 0f)
            return turn == 0f;

        foreach (int index in hollows)
        {
            Vector2 point = (Vector2)points[index];

            if (point == before || point == tip || point == after)
                continue;

            if (Vector2.Cross(toTip, point - before) * inside >= 0f
                && Vector2.Cross(toAfter, point - tip) * inside >= 0f
                && Vector2.Cross(toBefore, point - after) * inside >= 0f)
            {
                return false;
            }
        }

        return true;
    }

    private static int Before(int index, int count) => index == 0 ? count - 1 : index - 1;

    private static int After(int index, int count) => index + 1 == count ? 0 : index + 1;
}
