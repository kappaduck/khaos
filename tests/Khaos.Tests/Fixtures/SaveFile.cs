// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class SaveFile : IAsyncDisposable
{
    internal bool Flushed { get; private set; }

    public async ValueTask DisposeAsync()
    {
        await Task.Yield();
        Flushed = true;
    }
}
