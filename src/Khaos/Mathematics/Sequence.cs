// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Mathematics;

internal static class Sequence
{
    internal static bool TryGetSpan<T>(IEnumerable<T> items, out ReadOnlySpan<T> span)
    {
        if (items is T[] array)
        {
            span = array;
            return true;
        }

        if (items is List<T> list)
        {
            span = CollectionsMarshal.AsSpan(list);
            return true;
        }

        span = default;
        return false;
    }
}
