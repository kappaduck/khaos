// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tests.Helpers.Native;

internal sealed class SDLAllocationCount
{
    private int _live;

    internal int Live => _live;

    internal void Allocated() => _ = Interlocked.Increment(ref _live);

    internal void Freed() => _ = Interlocked.Decrement(ref _live);
}
