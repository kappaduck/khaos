// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Internal.Analyzers.Events.Helpers;

internal static class EventUnion
{
    internal static (EquatableArray<EventCase> Cases, ImmutableArray<(EventCase Dropped, EventCase Kept)> Conflicts) Resolve(IEnumerable<EventCase> cases)
    {
        List<EventCase> kept = [];
        List<(EventCase Dropped, EventCase Kept)> conflicts = [];

        foreach (EventCase @case in cases.OrderBy(static @case => @case.First).ThenBy(static @case => @case.Union.TypeName, StringComparer.Ordinal))
        {
            EventCase? clash = kept.Find(@case.Overlaps);

            if (clash is null)
            {
                kept.Add(@case);
            }
            else
            {
                conflicts.Add((@case, clash));
            }
        }

        return (kept.ToEquatableArray(), [.. conflicts]);
    }
}
