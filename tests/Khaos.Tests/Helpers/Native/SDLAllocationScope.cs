// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tests.Helpers.Native;

internal sealed class SDLAllocationScope : IDisposable
{
    internal SDLAllocationCount Count { get; } = new();

    internal int Live => Count.Live;

    public void Dispose() => SDLAllocations.End(this);
}
