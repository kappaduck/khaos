// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tests.Fixtures.Ponds;

internal sealed class Pond(string name) : IDisposable
{
    internal int Disposed { get; private set; }

    internal string Name { get; } = name;

    public void Dispose() => Disposed++;
}
