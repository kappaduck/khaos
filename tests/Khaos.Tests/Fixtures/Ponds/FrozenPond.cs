// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tests.Fixtures.Ponds;

internal sealed class FrozenPond : IDisposable
{
    public void Dispose() => throw new InvalidOperationException("The pond is frozen.");
}
